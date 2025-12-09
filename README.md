dotnet new webapi -n AiDashboard --use-controllers --output .

# 1. For connecting to the Postgres Database
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 8.0.8

# 2. For the "Safe Execution" service (Dapper is faster/easier for raw SQL)
dotnet add package Dapper --version 2.1.35

# 3. For JSON handling and Entity Framework core features
dotnet add package Microsoft.EntityFrameworkCore --version 8.0.8
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.8

docker-compose up --build

docker exec -it dashboard_db psql -U admin -d threataware_db -c "\copy device_inventory(device_name, os_type, last_online, location, tags, last_user, intune_status, sccm_status, def_atp_status, onprem_ad_connected, azure_ad_connected, servicenow_connected) FROM '/tmp/devices.csv' DELIMITER ',' CSV HEADER;"

Go to http://localhost:8080/api/query (or whatever route you defined) in Postman.

