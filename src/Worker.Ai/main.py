import psycopg2
import time
import json

# Database connection details (pointing to our new port 5433)
DB_CONFIG = {
    "host": "localhost",
    "port": 5433,
    "database": "underwriting_portal",
    "user": "admin",
    "password": "password123"
}

def process_applications():
    try:
        conn = psycopg2.connect(**DB_CONFIG)
        cur = conn.cursor()

        # 1. Look for 'Pending' applications
        cur.execute("SELECT \"Id\", \"AgentName\" FROM \"Applications\" WHERE \"Status\" = 'Pending' LIMIT 1;")
        row = cur.fetchone()

        if row:
            app_id, agent = row
            print(f"Checking application {app_id} for {agent}...")

            # 2. Simulate AI Processing (This is where Vertex AI will go later)
            print("Processing with Gemini 1.5 Flash...")
            time.sleep(3) # Simulate the "thought" time
            
            ai_result = {
                "confidence_score": 0.98,
                "extracted_language": "Bengali/English Mix",
                "risk_rating": "Low",
                "recommendation": "Auto-Approve"
            }

            # 3. Update the database: Mark as 'Completed' and save the JSON
            cur.execute(
                "UPDATE \"Applications\" SET \"Status\" = 'Completed', \"RawDataJson\" = %s WHERE \"Id\" = %s",
                (json.dumps(ai_result), app_id)
            )
            conn.commit()
            print(f"Done! Application {app_id} is now COMPLETED.")

        cur.close()
        conn.close()
    except Exception as e:
        print(f"Error: {e}")

print("AI Worker is alive and hunting for 'Pending' tasks...")
while True:
    process_applications()
    time.sleep(5)
