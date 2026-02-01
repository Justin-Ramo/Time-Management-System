-- Drop database if exists and create fresh
DROP DATABASE IF EXISTS time_management_system;
CREATE DATABASE time_management_system;
USE time_management_system;

-- Users table
CREATE TABLE users (
    id INT PRIMARY KEY AUTO_INCREMENT,
    username VARCHAR(50) UNIQUE NOT NULL,
    password VARCHAR(255) NOT NULL,
    email VARCHAR(100) UNIQUE NOT NULL,
    role ENUM('admin', 'user') DEFAULT 'user',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Tasks table - FIXED: Added DEFAULT CURRENT_TIMESTAMP
CREATE TABLE tasks (
    id INT PRIMARY KEY AUTO_INCREMENT,
    user_id INT,
    title VARCHAR(100) NOT NULL,
    description TEXT,
    status ENUM('pending', 'in_progress', 'completed') DEFAULT 'pending',
    priority ENUM('low', 'medium', 'high') DEFAULT 'medium',
    estimated_hours DECIMAL(5,2),
    actual_hours DECIMAL(5,2) DEFAULT 0,
    due_date DATE NOT NULL,
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,  -- FIXED: Added DEFAULT
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
);

-- Time entries table
CREATE TABLE time_entries (
    id INT PRIMARY KEY AUTO_INCREMENT,
    task_id INT,
    user_id INT,
    start_time DATETIME,
    end_time DATETIME,
    duration DECIMAL(5,2),
    description TEXT,
    entry_date DATE,
    FOREIGN KEY (task_id) REFERENCES tasks(id) ON DELETE CASCADE,
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
);

-- Insert default admin user with hashed password
-- Password: 'admin123' hashed using SHA256
INSERT INTO users (username, password, email, role) 
VALUES ('admin', 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', 'admin@system.com', 'admin');

-- Insert a test regular user
INSERT INTO users (username, password, email, role) 
VALUES ('john', 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', 'john@test.com', 'user');

-- Insert a test task
INSERT INTO tasks (user_id, title, description, status, priority, estimated_hours, due_date) 
VALUES (2, 'Test Task', 'This is a test task', 'pending', 'medium', 5.0, '2024-12-31');

-- Verify the data
SELECT 'Database created successfully!' as status;
SELECT COUNT(*) as user_count FROM users;
SELECT COUNT(*) as task_count FROM tasks;
SELECT username, email, role FROM users;
SELECT title, status, due_date FROM tasks;