from fastapi import FastAPI, HTTPException
from datetime import datetime  # <--- Add this line!
import pandas as pd
import numpy as np
import joblib

app = FastAPI()

# 1. Load the model and your historical data
model_data = joblib.load("sales_prediction_model.joblib")
# We load the data to calculate the 'rolling' values from the most recent records
df = pd.read_csv("daily_order_totals_20240101_to_20251112_exported_20260112_104055.csv") 
df['orderdate'] = pd.to_datetime(df['orderdate'])

# Get the reference start date from your data
MIN_DATE = df['orderdate'].min()
@app.get("/health")
async def health_check():
    # 1. Check Data Freshness
    latest_date = df['orderdate'].max()
    days_since_update = (datetime.now() - latest_date).days
    
    # 2. Check for Nulls in last 30 days
    null_count = df['tot_value'].tail(30).isnull().sum()
    
    status = "healthy"
    warnings = []

    if days_since_update > 2:
        status = "stale"
        warnings.append(f"Data has not been updated in {days_since_update} days.")
    
    if null_count > 0:
        status = "degraded"
        warnings.append(f"Found {null_count} missing values in recent sales records.")

    return {
        "status": status,
        "last_update": latest_date.strftime("%Y-%m-%d"),
        "total_records": len(df),
        "warnings": warnings,
        "timestamp": datetime.now().isoformat()
    }

@app.get("/predict")
async def predict_sales(date_str: str):
    try:
        target_date = pd.to_datetime(date_str)
        
        # --- ROLLING CALCULATION LOGIC ---
        # We take the last 7 and 30 days of 'tot_value' from our historical data
        # to match the logic: df['tot_value'].rolling(window=X).mean()
        raw_7 = df['tot_value'].tail(7).mean()
        raw_30 = df['tot_value'].tail(30).mean()
        
        # 2. Define a "Global Average" as a fallback
        global_avg = df['tot_value'].mean()

        # 3. Apply the fallback logic (If null, use global average)
        # np.isnan() or pd.isna() checks if the value is null
        rolling_7 = raw_7 if pd.notna(raw_7) else global_avg
        rolling_30 = raw_30 if pd.notna(raw_30) else global_avg
        
        target_features = {
            'days_since_start': (target_date - MIN_DATE).days,
            'day_of_week': target_date.dayofweek,
            'month': target_date.month,
            'quarter': target_date.quarter,
            'day_of_month': target_date.day,
            'week_of_year': target_date.isocalendar().week,
            'is_weekend': int(target_date.dayofweek >= 5),
            'rolling_avg_7': rolling_7,
            'rolling_avg_30': rolling_30
        }

        # Ensure feature order matches the training set exactly
        feature_names = [
            'days_since_start', 'day_of_week', 'month', 'quarter', 
            'day_of_month', 'week_of_year', 'is_weekend', 
            'rolling_avg_7', 'rolling_avg_30'
        ]
        
        X_values = [target_features[name] for name in feature_names]
        X_target = np.array([X_values])

        # Prediction logic
        if 'poly_features' in model_data:
            X_target_transformed = model_data['poly_features'].transform(X_target)
            prediction = model_data['model'].predict(X_target_transformed)[0]
        else:
            prediction = model_data['model'].predict(X_target)[0]

        return {
            "prediction_for": date_str,
            "predicted_value": round(float(prediction), 2)
        }

    except Exception as e:
        raise HTTPException(status_code=400, detail=str(e))

if __name__ == "__main__":
    import uvicorn
    uvicorn.run(app, host="0.0.0.0", port=8000)