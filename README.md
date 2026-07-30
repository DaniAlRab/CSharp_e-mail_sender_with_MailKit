# CSharp_e-mail_sender_With_MailKit
Add an e-mail message to a C# Application.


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


#  After these initial steps


