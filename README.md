# HRMS – Leave Management System

## 1. Project Overview

The HRMS (Human Resource Management System) – Leave Management System is a three-tier ASP.NET Core MVC web application developed using C# and SQL Server. The application uses ADO.NET for database connectivity and data access.

The system manages employee information, attendance, leave applications, leave balances and leave approval processes based on predefined organizational policies.

## 2. Prerequisites

The following software and technologies are required to run the application:
    | ASP.NET Core SDK / Runtime | 10.0 |
    | C# | 14 |
    | JavaScript | ES6 |
    | Bootstrap | 5.3.3 |
    | SQL Server Management Studio (SSMS) | 20.2 |
    | Microsoft SQL Server | 16.0.1000.6 |
    | Visual Studio Code | 1.148.0 |
    | Operating System | Windows 11 / Windows Server 2016 or later |

## 3. Database Configuration

Follow these steps to configure the database:

a.  Open SSMS and login with `sa`

b.  select `master` DB

c.  Run the script `db_script.sql`(which is provide in mail)

d.  Refresh Database and Open the new DB `db_leaveMgmt` 

e.  Open `New Query` window and run any Query like `SELECT * FROM dbo.MST_USER;`

f. Open the `appsettings.json` configuration file.

g. Update the database credentials and server details under the `ConnectionStrings.DefaultConnection` section.

h. Ensure that the SQL Server instance is running and the application has permission to access the database.

## 4. Setup Commands

No additional setup commands are required.

## 5. How to Run the Application

Open the project directory in the terminal and execute the following commands:

**Step 1: Build the application**
dotnet build

**Step 2: Run the application**
dotnet run


The application will start, and the URL will be displayed in the terminal.

## 6. Demo Credentials

The following demo credentials are available for testing different user roles.

| User ID | Password | Role |
| admin@example.com | 123 | Administrator |
| samar.kar@example.com | 123 | Manager |
| jone_doe@example.com | 123 | User |

**Default Password:** `123`

Note: These are demo credentials for testing purposes only. Passwords should be changed or secured before production deployment.

## 7. Role Permissions and Responsibilities

### A. Role Responsibilities

| Role | Responsibilities |
| Administrator | Manage system configuration, departments, designations, employees and leave-related settings. |
| HR | Configure leave types, allocate leave balances, manage holidays and monitor employee leave records. |
| Manager | Approve or reject leave applications submitted by team members. |
| Employee | Apply for leave, check leave balances and view leave history. |

### B. Role-Based Access Details

**1. Administrator**
- An Administrator is a system user but is not considered an employee.
- The Administrator has an entry in `MST_USER` but does not have an associated `EMP_ID` (NULL).
- Accessible forms include:
  - Dashboard
  - Employee Master
  - Leave Approval
  - Leave Balance

**2. Manager**
- A Manager is an employee as well as a system user.
- The Manager has entries in both `MST_EMPLOYEE` and `MST_USER`.
- Accessible forms include:
  - Attendance
  - Leave Application
  - Leave Approval
  - Leave Balance

**3. General Employee (User)**
- A general employee has entries in both `MST_EMPLOYEE` and `MST_USER`.
- The employee has limited access to the following forms:
  - Attendance
  - Leave Application

## 8. Design Assumptions

The application uses the following database tables to manage HRMS operations:

| Table Name | Description |
| MST_EMPLOYEE | Stores employee information. |
| MST_USER | Stores user credentials and authentication-related information. |
| MST_LEAVE | Maintains leave type master information. |
| DAT_LEAVE | Maintains employee leave balance information. |
| DAT_EMP_LEAVE | Stores employee leave-related transaction data. |
| ATTENDENCE_DTLS | Stores daily employee attendance details. |

**Note:** Table descriptions are based on the current application design and database structure.

## 9. Known Limitations

The HRMS Leave Management System has been developed based on the predefined project assignment requirements. The following limitations have been identified in the current implementation:

a. Automatic yearly leave initialization or reallocation is not available.

b. Paid leave calculations are not automated according to organizational leave policies.

c. The Leave Rejection (Not Approved) functionality is currently not working due to a technical issue.

d. Users cannot change their passwords through the application.

e. A centralized holiday calendar is not available.

f. Weekly-off configuration is not available.

g. Complex or multi-level leave approval workflows are not implemented.

These limitations are identified based on the current implementation and the developer's knowledge.

## 10. Short Summary

The HRMS Leave Management System is developed based on predefined project requirements and configurations. The application supports employee management, attendance tracking, leave applications, leave balance management and basic approval workflows. However, automated yearly leave initialization, policy-based paid leave calculation, holiday management, weekly-off configuration, advanced approval workflows and password management require further development.