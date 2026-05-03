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
