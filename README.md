# Student Course Registration App (VB.NET WinForms)

## How to run
1. Open terminal in this project folder.
2. Run:
   - `dotnet restore`
   - `dotnet run`
3. The app creates `registrations.db` automatically in the app startup folder.

## Project files
- `Program.vb` - startup entry point.
- `MainForm.vb` - first form for registration and feedback.
- `DetailsForm.vb` - second form to display saved students.
- `Models.vb` - OOP classes (`Person`, `Student`, `TeachingAssistant`).
- `StudentRepository.vb` - SQLite data access (`registrations.db`).
- `OOP_Explanation.md` - written answer for exam part (b).
- `SCREENSHOTS.md` - checklist for evidence images to include in submission.

## Sample output (expected behavior)
- When valid student data is entered and **Add Registration** is clicked:
  - Feedback label shows success message (for example: `Registered Student saved successfully.`).
  - Student appears in the right-side list on the main form.
  - Record is saved in SQLite (`registrations.db`) and persists after restart.
- When duplicate `StudentId` is entered:
  - Feedback label shows `Student ID already exists.`
- When **Open Details Form** is clicked:
  - A second form opens and displays all records in a table (`Student ID`, `Full Name`, `Course`, `Units`, `Role`).
