# The Feast House – Restaurant Management System  
## Software Requirements Specification – Use Cases (with Roles)  

**Business Name:** The Feast House  
**Domain:** Restaurant Management System  
**Contact Person:** Mrs. ZN Majozi  
**Email:** zukiswamajozi1@gmail.com  
**Phone:** 069 380 0269  

---

## ✅ Use Cases Overview (With Roles)

| No. | Use Case Name                | Actor(s) from SRS         | Mapped Role   | RoleId | Status        | Description |
|-----|------------------------------|----------------------------|---------------|--------|---------------|-------------|
| 1   | **Schedule Shift**           | Admin                      | Admin         | 1      | Completed     | Create and publish weekly staff rosters. |
| 2   | **Clock In**                 | Staff                      | Waiter, Driver | 5, 3   | Completed     | Record shift start time for attendance and payroll. |
| 3   | **Assign Task**              | Admin, Staff member        | Admin, Waiter, Driver | 1, 5, 3 | Completed | Delegate and perform daily operational duties. |
| 4   | **Clock Out**                | Staff                      | Waiter, Driver | 5, 3   | Completed     | Log end of shift; calculate hours worked. |
| 5   | **Request Leave**            | Staff                      | Waiter, Driver | 5, 3   | Completed     | Submit vacation/sick leave request. |
| 6   | **Approve Leave**            | Admin                      | Admin         | 1      | Completed     | Review and approve/reject leave requests. |
| 7   | **Process Payroll**          | Admin                      | Admin         | 1      | Completed     | Calculate wages, apply bonuses/deductions. |
| 8   | **Track Salary Records**     | Admin                      | Admin         | 1      | Completed     | Maintain salary records and generate financial summaries. |
| 9   | **Conduct Performance Reviews** | Admin, Staff, System   | Admin, Waiter | 1, 5 | Completed | Evaluate staff performance using system metrics and feedback. |
| 10  | **Manage Communication**     | Admin                      | Admin         | 1      | Completed     | Send announcements or updates to employees. |
| 11  | **Analyze Report**           | Admin                      | Admin         | 1      | Partial       | Generate and analyze financial and performance reports. |

---

## 📌 Use Case Descriptions

### 1. Schedule Shift
**Actor:** Admin → **Admin (RoleId = 1)**  
**Status:** Completed  
**Flow:**  
- Create/edit shift templates  
- Assign staff based on availability  
- Validate compliance  
- Publish via web application  
- Shift Types are standardized and determine times automatically:
  - Morning: 6:00 AM – 2:00 PM
  - Afternoon: 2:00 PM – 10:00 PM
  - Evening: 6:00 PM – 12:00 AM
  - Night: 10:00 PM – 6:00 AM

---

### 2. Clock In
**Actor:** Staff → **Waiter (RoleId = 5), Driver (RoleId = 3)**  
**Status:** Completed  
**Flow:**  
- Staff logs in to their dashboard
- System verifies identity and checks for scheduled shift (if validation enabled)
- Staff selects "Clock In" button
- System validates shift requirements and time windows
- Records start time with automatic status tracking
- Displays live duration counter during active session  

---

### 3. Assign Task
**Actors:**  
- Admin → **Admin (RoleId = 1)**  
- Staff member → **Waiter (RoleId = 5), Driver (RoleId = 3)**  
**Status:** Completed  
**Flow:**  
- Admin opens task module from dashboard
- Creates new task with title, description, and priority
- Selects staff member from dropdown (waiters and drivers)
- System validates staff member has scheduled shift for target date
- Assigns task to staff with automatic notifications
- Staff receives task in their dashboard and "My Tasks" view
- Staff can start task (Assigned → In Progress)
- Staff can mark task as completed with optional completion notes
- Admin can view all tasks and their statuses in "View All Tasks"
- Task history is tracked with timestamps and status changes  

---

### 4. Clock Out
**Actor:** Staff → **Waiter (RoleId = 5), Driver (RoleId = 3)**  
**Status:** Completed  
**Flow:**  
- Staff initiates clock out from dashboard
- System verifies identity and active clock-in session
- Records end time and automatically calculates total hours worked
- Updates attendance record with completion status
- Displays confirmation with formatted total hours (H:MM or "X minutes")
- Provides access to complete time tracking history with statistics

---

### 5. Request Leave
**Actor:** Staff → **Waiter (RoleId = 5), Driver (RoleId = 3)**  
**Status:** Completed  
**Flow:**  
- Staff accesses leave request form from dashboard
- Selects leave type (Annual, Sick, Emergency, Personal, Maternity/Paternity, Study)
- Specifies start and end dates with automatic duration calculation
- Provides detailed reason  
- Notes: Optional additional notes may be available depending on staff role
- System validates dates (no past dates, end >= start date)
- System calculates total days and creates pending request
- Request automatically submitted for admin review
- Staff can view all their leave requests with status tracking

---

### 6. Approve Leave
**Actor:** Admin → **Admin (RoleId = 1)**  
**Status:** Completed  
**Flow:**  
- Admin views all leave requests with filtering by status and staff member
- Reviews pending requests with complete staff and leave details
- System displays comprehensive request information (dates, duration, reason, notes)
- Admin adds optional comments and selects approve/reject decision
- System updates request status and records admin decision with timestamp
- Staff receives updated status with admin comments
- Complete audit trail maintained for all decisions
- Leave statistics and reporting available for management oversight  

---

### 7. Process Payroll
**Actor:** Admin → **Admin (RoleId = 1)**  
**Status:** Completed  
**Flow:**  
- Admin accesses Payroll Dashboard for overview of all payroll statistics
- Configures individual staff payroll settings with daily rates, bonuses, and deductions
- Selects staff member for payroll processing
- System automatically calculates salary based on last 30 days of actual work
- Reviews detailed payroll breakdown showing each day worked and compensation
- Processes payroll with approval workflow (Pending → Approved → Paid)
- Maintains complete payroll history with audit trail
- Tracks payment status and generates payment references

---

### 8. Track Salary Records
**Actor:** Admin → **Admin (RoleId = 1)**  
**Status:** Completed  
**Flow:**  
- Maintain payroll records  
- Generate salary summaries and insights  
- Export for planning/reporting  

---

### 9. Conduct Performance Reviews
**Actors:**  
- Staff → **Waiter (RoleId = 5)**  
- System  
**Status:** Completed  
**Flow:**  
- Admin configures review cycle  
- System compiles metrics  
- Admin and staff complete evaluations  
- Peer reviews submitted  
- Bonuses/incentives processed  

**Implemented Features:**
- Admin: Performance Reviews overview with metrics per staff, create review action, view staff self‑assessment submission status and self‑rating
- Staff (Waiter/Driver): Dashboard Quick Actions link to “My Performance Reviews”, create self‑assessment for a period, save draft, and submit

#### Admin Role Features
- Assessment Review Interface
  - Click on any staff member to open their assessment review panel
  - Side-by-side view: system metrics vs. staff self-assessment responses
  - Quick rating tools (1-5 stars, performance scales, or grade dropdowns)
  - Expandable feedback text areas for detailed comments
- Review Status Management
  - Visual indicators showing which staff have submitted self-assessments
  - Color-coded status: "Pending Staff Input" → "Ready for Admin Review" → "Review Complete"
  - Bulk actions to mark multiple reviews as complete
  - Filter by review status (unreviewed, in-progress, completed)
- Interactive Rating & Feedback Tools
  - Quick-select rating buttons for different performance areas
  - Template feedback options with ability to customize
  - Drag-and-drop to prioritize staff needing immediate attention
  - Save draft reviews and return later to complete

#### Staff Role Features
- Self-Assessment Interface
  - Interactive self-assessment forms with rating scales and text responses
  - View their own performance metrics (days worked, tasks completed, etc.)
  - Progress indicator showing assessment completion status
  - Save draft responses and return later to complete
- Review Viewing
  - Read admin feedback and ratings once reviews are completed
  - View final assessment results
  - Access historical performance reviews
  - Simple, read-only dashboard showing their key metrics

---

### 10. Manage Communication
**Actor:** Admin → **Admin (RoleId = 1)**  
**Status:** Completed  
**Flow:**  
- Create new notification  
- Select recipients (All Staff, by Role, specific Users, or email list)  
- Save as Draft or Send immediately  
- System tracks status (Sent, Draft, Failed) and shows history with actions  

---

### 11. Analyze Report
**Actor:** Admin → **Admin (RoleId = 1)**  
**Status:** Partial  
**Flow:**  
- Admin selects report type and parameters  
- System processes and displays report  
- Admin reviews and exports  

**Implemented Features:**
- Staff Attendance Reports (date range filtering, staff filtering)
- Daily Attendance Summary (scheduled vs actual attendance)
- Time tracking analytics with grouped data presentation
- Export-ready tabular views

**Planned Business Forecast & Performance Reports:**
- **Staff Performance Analytics**
  - Historical performance trends by staff member
  - Punctuality metrics (late clock-ins, missed shifts)
  - Task completion efficiency rates
  - Performance review score aggregation
- **Financial Metrics Dashboard**
  - Payroll cost forecasting based on historical data
  - Staff utilization optimization recommendations
  - Labor cost analysis by role and department
  - Cost-per-hour efficiency metrics
- **Operational Insights**
  - Staff scheduling optimization recommendations
  - Leave pattern analysis and impact on operations
  - Peak staffing needs prediction
  - Task assignment efficiency metrics
- **PDF Report Generation**
  - Professional-grade stakeholder reports
  - Executive summaries with key metrics
  - Detailed appendices with supporting data
  - Customizable report templates for different stakeholders

---

## 🆕 Additional Implemented Features

### View Schedule (Staff Feature)
**Actor:** Staff → **Waiter (RoleId = 5), Driver (RoleId = 3)**  
**Status:** Completed  
**Description:** Allows staff to view their scheduled shifts  
**Flow:**  
- Staff accesses "My Schedule" from dashboard
- System displays upcoming shifts (from today onwards)
- Shows past shifts (last 7 days) for reference
- Displays shift details: date, times, duration, type, notes
- Color-coded status indicators (Today/Upcoming/Past)
- Human-readable duration formatting (e.g., "2 hours 30 minutes")

### System Settings Management
**Actor:** Admin → **Admin (RoleId = 1)**  
**Status:** Completed  
**Description:** Configure application-wide settings  
**Flow:**  
- Admin accesses System Settings
- Configures shift validation requirements
- Updates setting for "RequireScheduledShift" (Required/Optional)
- System applies settings to clock-in validation

### Shift Validation & Time Windows
**Actor:** System  
**Status:** Completed  
**Description:** Automatic validation of clock-in times against scheduled shifts  
**Flow:**  
- System checks if RequireScheduledShift setting is enabled
- Validates if staff member has scheduled shift for current day
- Allows clock-in 15 minutes early, 30 minutes late
- Prevents unauthorized clock-ins outside shift windows

### Driver Dashboard & Management
**Actor:** Staff → **Driver (RoleId = 3)**  
**Status:** Completed  
**Description:** Comprehensive dashboard for driver-specific operations  
**Flow:**  
- Driver dashboard with overview of today's tasks, shifts, and time tracking
- Clock in/out functionality with live duration tracking
- Access to delivery management and QR scanning for deliveries
- Time records with statistics (this week, this month, all time)
- Schedule viewing with detailed shift information
- Task management with start/complete functionality
- Integration with existing delivery and scanning systems

### Leave Management System with Balance Tracking
**Actor:** Admin → **Admin (RoleId = 1)**, Staff → **Waiter (RoleId = 5), Driver (RoleId = 3)**  
**Status:** Completed  
**Description:** Comprehensive leave request and approval system with automated balance tracking and robust error handling  
**Flow:**  
- **Staff Functionality:**
  - Request leave with multiple types (Annual, Sick, Emergency, Personal, Maternity/Paternity, Study)
  - Real-time leave balance validation with automatic balance calculation on first access
  - View personal leave balance earned from days worked with defensive null handling
  - Real-time date validation and duration calculation
  - View personal leave history with status tracking
  - Access admin comments and decision explanations
  - Automatic balance refresh ensures accurate display even for new users
- **Admin Functionality:**
  - Configure leave balance system (days worked per leave day earned)
  - View all leave requests with filtering and search capabilities
  - Monitor staff leave balances with comprehensive dashboard using strongly-typed ViewModels
  - Process requests with approve/reject workflow and balance tracking
  - Manual and automatic leave balance recalculation with debug tools
  - Add administrative comments for decision transparency
  - Leave statistics dashboard with approval rates, trends, and visual charts
  - Complete audit trail for all leave decisions
  - System settings management for balance calculation parameters
- **Automated Balance System:**
  - Automatic leave balance calculation based on clock-in/clock-out records
  - Configurable earning rate (default: 1 leave day per 20 days worked)
  - Real-time balance updates on staff clock-out with error handling
  - Balance validation prevents over-requesting leave
  - Tracks total days worked, leave earned, and leave used
  - Comprehensive balance reporting and analytics with null-safe operations
  - Smart recalculation triggers (weekly refresh, first-time access)
- **Technical Implementation:**
  - Strongly-typed ViewModels prevent runtime binding errors
  - Defensive programming with null-coalescing operators
  - Automatic balance calculation for legacy users without historical data
  - Entity Framework optimizations with materialized queries for performance
  - Cross-controller consistency with shared helper methods

### System Robustness & Error Handling
**Actor:** System  
**Status:** Completed  
**Description:** Comprehensive error handling and system reliability improvements  
**Implementation:**  
- **Null Reference Protection:**
  - Defensive coding patterns with null-coalescing operators throughout all views
  - Automatic calculation triggers for uninitialized user data
  - Graceful fallbacks for missing or corrupted data
- **Database Integrity:**
  - Entity Framework relationship configuration to prevent cascade delete conflicts
  - Proper foreign key handling with explicit `WillCascadeOnDelete(false)`
  - Transaction safety for complex operations
- **View Engine Reliability:**
  - Strongly-typed ViewModels replace anonymous objects to prevent runtime binding errors
  - Compile-time type checking for all view property access
  - Consistent model passing patterns across all controllers
- **User Experience:**
  - Automatic data refresh for stale information
  - Real-time balance calculations without manual intervention
  - Silent error handling that doesn't disrupt user workflows

### Payroll Management System
**Actor:** Admin → **Admin (RoleId = 1)**  
**Status:** Completed  
**Description:** Comprehensive payroll processing system based on actual days worked with configurable rates and deductions  
**Flow:**  
- **Admin Dashboard:**
  - Real-time payroll statistics (total staff, pending/approved/paid payrolls)
  - Financial overview with pending amounts and monthly payment totals
  - Quick access to all payroll functions
  - Recent payroll history with status tracking
- **Payroll Settings Management:**
  - Individual staff payroll configuration with daily rates
  - Configurable bonus amounts and descriptions
  - Deductible amounts and reasons (uniform costs, insurance, etc.)
  - Automatic default settings creation for new staff
  - Complete settings history and audit trail
- **Payroll Processing:**
  - Automatic calculation based on last 30 days of actual work
  - Integration with time tracking system for accurate day counts
  - Detailed breakdown showing each day worked and compensation
  - Support for bonuses and deductions with descriptions
  - Three-stage approval workflow (Pending → Approved → Paid)
  - Payment reference tracking for financial records
- **Technical Implementation:**
  - Database models: PayrollSettings, Payroll, PayrollItem
  - Strongly-typed ViewModels for all payroll operations
  - Entity Framework cascade delete prevention
  - Real-time calculations based on TimeTracking records
  - Comprehensive error handling and validation
  - Audit trail for all payroll transactions

---

## 🎭 Roles Used

| Role     | RoleId | Description |
|----------|--------|-------------|
| Admin    | 1      | System administrator with full access, scheduling and task delegation authority |
| Manager  | 2      | Oversees operations and staff management |
| Driver   | 3      | Delivery staff handling shift work, deliveries, tasks, and QR scanning operations |
| Chef     | 4      | Kitchen staff responsible for food preparation |
| Waiter   | 5      | Service staff handling shift work, leave, and tasks |
| Cleaner  | 6      | Maintains cleanliness and hygiene standards |
| Assessor | 7      | Reviewer role used in performance reviews |

## 📊 Implementation Summary

**Core Use Cases Completed: 9/11 (82%)**
- ✅ Schedule Shift (Admin)
- ✅ Clock In/Out (Staff) 
- ✅ Assign Task (Admin/Staff)
- ✅ Request Leave (Staff)
- ✅ Approve Leave (Admin)
- ✅ Process Payroll (Admin)
- ✅ Manage Communication (Admin)
- ✅ Conduct Performance Reviews (Admin/Staff)
- ⚠️ Analyze Report (Partial - attendance reports complete, business forecasting in development)

**Additional Features Completed: 6**
- ✅ View Schedule (Staff)
- ✅ System Settings Management
- ✅ Driver Dashboard & Management
- ✅ Leave Management with Balance Tracking
- ✅ System Robustness & Error Handling
- ✅ Payroll Management System

**Total Features Implemented: 13**
**System Reliability: Production-Ready**

## 📊 Status Legend

- **Completed**: Use case is fully implemented, tested, and production-ready
- **Partial**: Use case is partially implemented but needs additional work
- **Not Completed**: Use case has not been implemented yet

## 🚀 Recent Improvements (Latest Session)

- **Business Forecasting Module**: Planning comprehensive business forecasting system focused on staff performance and financial metrics
- **Performance Review System**: Completed implementation of the performance review system with all admin and staff features
- **Enhanced Error Handling**: Implemented comprehensive null reference protection and runtime binding error prevention
- **Leave Balance System**: Fully automated balance calculation with real-time updates and defensive programming
- **Strongly-Typed ViewModels**: Replaced anonymous objects with strongly-typed models for compile-time safety
- **Database Integrity**: Added proper Entity Framework relationship configuration to prevent conflicts
- **User Experience**: Automatic data refresh and silent error handling for seamless operation
