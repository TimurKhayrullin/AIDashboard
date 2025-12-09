-- Create a table to match the device inventory
CREATE TABLE device_inventory (
    id SERIAL PRIMARY KEY,
    device_name VARCHAR(50) NOT NULL UNIQUE,
    os_type VARCHAR(20), -- e.g., 'Windows', 'macOS', 'Linux'
    last_online TIMESTAMP WITH TIME ZONE,
    location VARCHAR(100),
    tags TEXT, -- Storing as comma-separated values for simplicity
    last_user VARCHAR(100),
    
    -- Security System Statuses (mapped from icons: 'Healthy', 'Warning', 'disconnected', 'Error')
    intune_status VARCHAR(20),
    sccm_status VARCHAR(20),
    def_atp_status VARCHAR(20),
    
    -- Connected Systems (mapped from checks/dots: True/False)
    onprem_ad_connected BOOLEAN DEFAULT FALSE,
    azure_ad_connected BOOLEAN DEFAULT FALSE,
    servicenow_connected BOOLEAN DEFAULT FALSE
);

-- Optional: Create an index for faster searching by device name or user
CREATE INDEX idx_device_search ON device_inventory(device_name, last_user);