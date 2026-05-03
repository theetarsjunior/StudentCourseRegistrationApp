# Application Programming II - OOP Explanation

## Designed Application
**Title:** Student Course Registration System  
**Technology:** VB.NET Windows Forms  
**Forms Used:**
- `MainForm` - captures student registration details and gives feedback.
- `DetailsForm` - displays all registered students in a grid.

The application allows users to input:
- Student ID
- Student full name
- Course code
- Units
- Optional teaching assistant details

It provides instant feedback (success or error messages) and displays stored records.

---

## i) Encapsulation
Encapsulation is implemented in the `Student` class by making the student ID field private and controlling access using a public property:

- Private field: `_studentId`
- Public property: `StudentId`
- Validation logic is enforced in the `Set` block so empty IDs are rejected.

This protects internal data and ensures student objects are always valid.

---

## ii) Inheritance
Inheritance is implemented using a base class and derived classes:

- `Person` (base abstract class)
- `Student` inherits from `Person`
- `TeachingAssistant` inherits from `Student`

This allows the program to reuse shared properties like `FullName` while extending behavior for special student types (teaching assistants).

---

## iii) Polymorphism
Polymorphism is implemented with method overriding:

- `Person` defines `MustOverride Function GetRoleDescription()`
- `Student` overrides it to return `"Registered Student"`
- `TeachingAssistant` overrides it to return `"Teaching Assistant (Student + Helper Duties)"`

When the application calls `GetRoleDescription()`, the correct version runs depending on the object type at runtime.

---

## iv) Abstraction
Abstraction is implemented through the `Person` abstract class:

- `Person` is declared as `MustInherit`
- It declares abstract behavior (`MustOverride`) without implementation details

This provides a clean model of "a person in the system" while forcing concrete classes (`Student`, `TeachingAssistant`) to define specific behavior.

---

## Event Handling and User Feedback
The interface includes event-driven programming:

- `btnAdd.Click` -> validates input and registers students
- `chkIsTa.CheckedChanged` -> enables/disables TA lab input
- `btnOpenDetails.Click` -> opens second form and shows saved records

Feedback is shown through `lblFeedback` with color-coded success/error messages.

---

## Database Connection
This implementation is connected to a real SQLite database using `Microsoft.Data.Sqlite`.

- Database file: `registrations.db`
- Table used: `Students`
- Operations implemented:
  - Insert new registration
  - Retrieve all registrations
  - Prevent duplicate `StudentId` values through a primary key

This means data is persistent and still available after the application is closed and reopened.
