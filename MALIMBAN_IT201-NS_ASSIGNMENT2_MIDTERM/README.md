# Productivity & Habit Tracker MDI System

## Overview
A comprehensive Windows Forms application built with .NET Framework 4.7.2 that helps users manage their daily tasks, track habits, journal their thoughts, and use a focus timer for productivity.

## Features

### 1. **MDI Parent Form (MDIProductivityDashboard)**
- Central dashboard interface with MenuStrip and ToolStrip navigation
- Window arrangement options (Cascade, Tile Horizontal, Tile Vertical)
- Prevents duplicate child form instances
- Maximized window state by default

### 2. **Daily Planner Form**
- **Input Fields:**
  - Task Name (TextBox)
  - Priority Level (ComboBox: High/Medium/Low)
- **Buttons:**
  - Add Task - Adds task to the list with priority
  - Clear - Clears input fields
  - Delete Task - Removes selected task
- **Display:**
  - ListBox showing all tasks with priority labels
- **Validation:**
  - No empty task names allowed
  - Shows error messages for invalid inputs

### 3. **Habit Tracker Form**
- **Input Fields:**
  - Habit Name (TextBox)
- **Buttons:**
  - Add Habit - Adds new habit to active list
  - Mark Done - Moves habit to completed list
  - Clear - Clears input field
- **Display:**
  - Active Habits ListBox
  - Completed Habits ListBox
- **Features:**
  - Prevents duplicate habits
  - Tracks completed vs. active habits
  - Exception handling for all operations

### 4. **Notes / Journal Form**
- **Controls:**
  - Multi-line TextBox for writing notes
  - Character counter
  - Save Note Button - Saves to notes.txt file
  - Clear Button - Clears with confirmation dialog
- **Features:**
  - Loads previously saved notes on startup
  - Character count display
  - Persistent storage using file I/O
  - Exception handling for file operations

### 5. **Focus Timer Form**
- **Input:**
  - Time in minutes (TextBox, default: 25)
- **Buttons:**
  - Start - Begins countdown timer
  - Stop - Stops and resets timer
- **Display:**
  - Large countdown timer display (MM:SS format)
- **Features:**
  - Numeric validation for timer input
  - Prevents negative/invalid inputs
  - Completion notification with MessageBox
  - Disables input during timer operation

### 6. **About Form**
- Displays system information
- Shows developer information
- Version and creation date
- Non-resizable dialog window
- Centered on screen

## MenuStrip Structure

### Dashboard Menu
- Daily Planner → Opens Daily Planner Form
- Habit Tracker → Opens Habit Tracker Form
- Notes / Journal → Opens Notes Form
- Focus Timer → Opens Focus Timer Form
- Exit → Closes the application

### Window Menu
- Cascade → Arranges MDI children in cascade layout
- Tile Horizontal → Arranges MDI children horizontally
- Tile Vertical → Arranges MDI children vertically

### Help Menu
- About → Opens About Form

## ToolStrip Buttons
Quick navigation buttons for:
- Daily Planner
- Habit Tracker
- Notes / Journal
- Focus Timer
- Separator
- About

## Key Design Features

### Duplicate Prevention
Each child form is instantiated only once. If the form is closed (IsDisposed), it creates a new instance. Otherwise, it brings the existing form to focus.

### Exception Handling
- Try-catch blocks in all button click events
- User-friendly error messages via MessageBox
- Input validation before processing

### Input Validation
- Empty field checks
- Numeric validation for timer input
- Positive number validation
- Duplicate entry prevention

### MDI Container
- IsMdiContainer = true on main form
- All child forms set with MdiParent = MDIProductivityDashboard
- Window arrangement functions for better organization

## Technical Details

**Language:** C#  
**Framework:** .NET Framework 4.7.2  
**Application Type:** Windows Forms (MDI)  
**Namespace:** MALIMBAN_IT201_NS_ASSIGNMENT2_MIDTERM

## File Structure
```
MALIMBAN_IT201-NS_ASSIGNMENT2_MIDTERM/
├── Form1.cs / Form1.Designer.cs (MDIProductivityDashboard)
├── DailyPlannerForm.cs / DailyPlannerForm.Designer.cs
├── HabitTrackerForm.cs / HabitTrackerForm.Designer.cs
├── NotesForm.cs / NotesForm.Designer.cs
├── FocusTimerForm.cs / FocusTimerForm.Designer.cs
├── AboutForm.cs / AboutForm.Designer.cs
├── Program.cs
└── [Other project files]
```

## Usage

### Running the Application
1. Open Visual Studio
2. Build the solution
3. Run the application

### Navigating Between Forms
- Use MenuStrip Dashboard menu items
- Use ToolStrip buttons for quick access
- Click Window menu to arrange open forms

### Daily Planner
1. Enter task name
2. Select priority
3. Click "Add Task"
4. View all tasks with priorities in the list

### Habit Tracker
1. Enter habit name
2. Click "Add Habit"
3. Select habit and click "Mark Done" to move to completed
4. Track completion progress

### Notes / Journal
1. Type notes in the TextBox
2. Character count updates automatically
3. Click "Save Note" to persist to file
4. Notes reload when form reopens

### Focus Timer
1. Enter time in minutes (or use default 25)
2. Click "Start"
3. Watch countdown timer
4. Click "Stop" to cancel, or let timer finish
5. Notification shows when time's up

## Future Enhancements
- Database integration for data persistence
- User login system
- Email reminders
- Statistics and progress tracking
- Customizable timer presets
- Data export functionality

---

**Assignment:** IT201 - NS Assignment 2 Midterm  
**Version:** 1.0  
**Last Updated:** 2024
