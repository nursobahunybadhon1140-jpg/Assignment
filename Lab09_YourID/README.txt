VISUAL STUDIO DESIGNER EDITION
Open Lab09_YourID.sln in Visual Studio. In Solution Explorer expand Forms.
Double-click LoginForm.cs or right-click it and choose View Designer (Shift+F7).
Double-click a button on the design surface to open its existing Click method.
Example: Login opens btnLogin_Click in LoginForm.cs. Press F7 for code.
Use Toolbox and Properties to add, move or style controls. Save with Ctrl+S.
The nested .Designer.cs and .resx files are maintained by Visual Studio.
All five designs can be opened before database setup. F5 requires setup.

ShopEase | CSC 2210 | Lab 09

1. Extract the ZIP. Use Windows, Visual Studio with .NET desktop development,
   .NET Framework 4.8 targeting pack and SQL Server Express LocalDB.
2. In Visual Studio open Lab09_YourID.sln. Open View > SQL Server Object
   Explorer. Connect to (localdb)\MSSQLLocalDB with Windows Authentication.
   Open New Query on that server. Paste all of Database\Setup.sql and execute.
   You should see six accounts. The lab uses ShopEaseLab09. Running Setup.sql
   again leaves existing tables untouched. No other lab database is needed.
   For SQL Express or another instance run the script there and set Data Source
   in App.config to that same instance, e.g. .\SQLEXPRESS.
3. Build > Rebuild Solution, then F5.
4. Test admin, karim and rafi with classroom password 1234. Check tanvir
   (pending) and sadia (suspended) before changing statuses. Select filters
   then click Search. Reset clears filters. Restart after three refusals.
5. For submission close Visual Studio. In the .sln and .csproj text replace
   Lab09_YourID with Lab09_ followed by your ID. Rename both files and their
   folder the same way, retaining file extensions. Reopen the renamed .sln.
   Fill the cover fields in the editable report and export a new PDF.
6. Query comparison uses one safe database lookup and describes the unsafe
   outcome from manual Fig. 9.7. No unsafe login is shipped. For the live
   unsafe demonstration use the instructor's separate InjectionDemo in class.

Use fictional records only. The sample credentials, SHA-256 and temporary
button lock are for the lab. Do not deploy this classroom project publicly.
