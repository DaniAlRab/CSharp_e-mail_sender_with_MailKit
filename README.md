# C# e-mail Sender with MailKit

Add an e-mail sender to your C# Application.


#  Creating a Console Application in Visual Studio

To create a console application in Visual Studio, open the IDE, click **Create a new project**, select the **Console App** template, configure your project details, and click **Create**. 

---

### 1. Initialize the Project
1. Launch **Visual Studio**.
2. On the start window, select **Create a new project**.
3. In the search box at the top, type `console`.
4. Filter by your preferred language:
   * **For C#**: Choose **Console App** (labeled with tags like *C#, Windows, Linux, macOS*).
   * **For C++**: Choose **Console App** (labeled with tags like *C++, Windows, Console*).
5. Click **Next**.

> 💡 **Missing Templates?** If you do not see these options, click **Install more tools and features** to open the Visual Studio Installer. Select the **.NET desktop development** (for C#) or **Desktop development with C++** workload, then click **Modify**.

---

### 2. Configure Project Details
1. **Project Name**: Enter a name for your application (e.g., `HelloWorld`).
2. **Location**: Choose where you want to save your project files.
3. Click **Next** (or **Create** if using C++).
4. For .NET projects, select your desired **Target Framework** version (such as **.NET 8.0**) and click **Create**.

---

### 3. Write and Edit the Code
Visual Studio automatically generates a foundational project structure.

* **For C#**: Locate the `Program.cs` file in the **Solution Explorer** panel on the right side. By default, it includes top-level code:
  ```csharp
  Console.WriteLine("Hello, World!");
  ```
* **For C++**: Locate your project's main `.cpp` file. It features a standard entry point:
  ```cpp
  #include <iostream>

  int main() {
      std::cout << "Hello World!\n";
  }
  ```

---

### 4. Run and Test the Application
* **With Debugging**: Press **F5** or click the green **Start** arrow on the top toolbar to run the app with active breakpoints.
* **Without Debugging**: Press **Ctrl + F5** to run the app and keep the terminal window open to review final outputs.


#  After these initial steps...

# Install MailKit Using NuGet in Visual Studio

You can install the **MailKit** package into your .NET application using three different methods in Visual Studio. Choose the option that best fits your workflow.

---

### Option 1: Using the NuGet Package Manager (UI)
1. Open your project in **Visual Studio**.
2. Right-click your project name in the **Solution Explorer** panel on the right.
3. Select **Manage NuGet Packages...** from the context menu.
4. Click on the **Browse** tab at the top-left of the Package Manager window.
5. In the search bar, type `MailKit`.
6. Select **MailKit** (by Jeffrey Stedfast) from the search results.
7. Click the **Install** button on the right-side properties panel.
8. Click **Apply** or **OK** on any confirmation dialogs to complete the installation.

---

### Option 2: Using the Package Manager Console (CLI)
1. Go to the top menu and select **Tools** > **NuGet Package Manager** > **Package Manager Console**.
2. Ensure the **Default project** dropdown menu at the top of the console matches your target project.
3. Type the following command and press **Enter**:
   ```powershell
   Install-Package MailKit
   ```

---

### Option 3: Using the .NET CLI
1. Open your terminal of choice (Command Prompt, PowerShell, or Visual Studio Terminal).
2. Navigate to the directory containing your project's `.csproj` file:
   ```bash
   cd path/to/your/project
   ```
3. Run the following command:
   ```bash
   dotnet add package MailKit
   ```

---

### Verify the Installation
To confirm MailKit was installed successfully, open your project's code file (e.g., `Program.cs`) and verify you can import the namespaces without errors:

```csharp
using MimeKit;
using MailKit.Net.Smtp;
```


#  Use this example code 

[e-mail_sender.cs](./e-mail_sender.cs)

### Modify the Fields to your e-mail settings


   ```C#
message.From.Add(new MailboxAddress("Sender Name", "transmitter@yahoo.com.br")); = Your e-mail sender line

   ```

   ```C#
message.To.Add(new MailboxAddress("Recipient Name", "receiver@gmail.com")); Your e-mail receiver line
   ```

"Hello from C# and MailKit!" = Subject Message

smtp.gmail.com = Your SMTP Server 

"your_app_password" = Your app Password or token


# e-mail sent example successfully:

![Alt](./e-mail_sent_sucessfully.png)


# e-mail received example successfully:

![Alt](./e-mail_received_sucessfully.png)






