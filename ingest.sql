COPY device_inventory(device_name, os_type, last_online, location, tags, last_user, intune_status, sccm_status, def_atp_status, onprem_ad_connected, azure_ad_connected, servicenow_connected)
FROM '/path/to/your/devices.csv'
DELIMITER ','
CSV HEADER;