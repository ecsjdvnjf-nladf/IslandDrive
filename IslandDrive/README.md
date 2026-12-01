# IslandDrive.Web

##	Project Structure

`Controllers/`: handles incoming HTTP requests while also interacting with models/services to process business logic or data, 
and selects the appropriate view or response to return to the user.

`Models/`: represents the application's data structures, business entities, validation rules and ViewModels used to pass data 
between controllers and views.

`Views/`: uses Razor templates(.cshtml) responsible for the user interface. Vews combine HTML and C# code to dynamically render 
data provided by controllers.

`wwwroot/`: serves as the web root directory for static assets, such as CSS stylesheets, JavaScript files, images and client-side 
libraries, that are directly accessible by the browser.

`Program.cs`: this is the main entry point of the application that configures services like the controllers and views 
and sets up the HTTP request middleware pipeline and starts the web server.