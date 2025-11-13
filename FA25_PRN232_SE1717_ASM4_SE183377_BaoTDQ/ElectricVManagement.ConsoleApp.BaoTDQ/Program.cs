using ElectricVManagementWCFServiceReference;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

var client = new CustomersBaoTDQSoapServiceClient(
    CustomersBaoTDQSoapServiceClient.EndpointConfiguration.BasicHttpBinding_ICustomersBaoTDQSoapService
);

while (true)
{
    Console.WriteLine("\n============ SOAP CUSTOMER MANAGEMENT ============");
    Console.WriteLine("1. Get all customers");
    Console.WriteLine("2. Get customer by ID");
    Console.WriteLine("3. Create new customer");
    Console.WriteLine("4. Update customer");
    Console.WriteLine("5. Delete customer");
    Console.WriteLine("6. Exit");
    Console.Write("Choose: ");
    var input = Console.ReadLine();

    switch (input)
    {
        case "1":
            await GetAll(client);
            break;
        case "2":
            await GetById(client);
            break;
        case "3":
            await Create(client);
            break;
        case "4":
            await Update(client);
            break;
        case "5":
            await Delete(client);
            break;
        case "6":
            Console.WriteLine("Bye!");
            return;
        default:
            Console.WriteLine("Invalid choice! Try again.");
            break;
    }
}

static async Task GetAll(CustomersBaoTDQSoapServiceClient client)
{
    Console.WriteLine("\n>>> Get All Customers");

    var items = await client.GetAllAsync();

    if (items == null || items.Length == 0)
    {
        Console.WriteLine("No customers found!");
        return;
    }

    foreach (var item in items)
    {
        Console.WriteLine(
            $"ID: {item.CustomerBaoTdqid,-5} " +
            $"Name: {item.FullName,-20} " +
            $"Phone: {item.PhoneNumber,-15} " +
            $"Email: {item.Email,-25} " +
                        $"DOB: {UnixToDate(item.DateOfBirth),-12} " +

            $"VIP: {(item.IsVip ? "Yes" : "No"),-5} " +
            $"Consultant: {item.SalesConsultantName,-20} " +
            $"Total: {item.TotalSpent:N0}₫"
        );
    }
}
static async Task GetById(CustomersBaoTDQSoapServiceClient client)
{
    Console.Write("\nEnter ID: ");
    int id = int.Parse(Console.ReadLine());

    var customer = await client.GetByIdAsync(id);

    if (customer == null)
    {
        Console.WriteLine("Customer not found!");
        return;
    }

    Console.WriteLine($"ID: {customer.CustomerBaoTdqid}");
    Console.WriteLine($"Name: {customer.FullName}");
    Console.WriteLine($"Phone: {customer.PhoneNumber}");
    Console.WriteLine($"Email: {customer.Email}");
    Console.WriteLine($"Address: {customer.Address}");
    Console.WriteLine($"Date of Birth: {UnixToDate(customer.DateOfBirth)}");
    Console.WriteLine($"VIP: {customer.IsVip}");
    Console.WriteLine($"TotalSpent: {customer.TotalSpent:N0}₫");
    Console.WriteLine($"Sales Consultant Id: {customer.SalesConsultantId}");
    Console.WriteLine($"Sales Consultant Name: {customer.SalesConsultantName}");
}
static async Task Create(CustomersBaoTDQSoapServiceClient client)
{
    Console.WriteLine("\n>>> Create New Customer");

    string fullName = GetRequiredString("Full name");
    string phone = GetValidPhone("Phone");
    string email = GetValidEmail("Email");

    Console.Write("Address: ");
    string address = Console.ReadLine();

    int? dob = GetValidDobUnix("Date of Birth");

    Console.Write("Is VIP? (y/n): ");
    bool isVip = Console.ReadLine()?.Trim().ToLower() == "y";

    Console.Write("Sales Consultant Id: ");
    int saleId = int.Parse(Console.ReadLine() ?? "0");

    var request = new CustomersBaoTdq
    {
        FullName = fullName,
        PhoneNumber = phone,
        Email = email,
        Address = address,
        DateOfBirth = dob,
        IsVip = isVip,
        SalesConsultantId = saleId
    };

    var result = await client.CreateAsync(request);
    Console.WriteLine(result > 0 ? "✅ Created successfully!" : "❌ Create failed.");
}


static async Task Update(CustomersBaoTDQSoapServiceClient client)
{
    Console.Write("\nEnter ID to update: ");
    int id = int.Parse(Console.ReadLine());

    var customer = await client.GetByIdAsync(id);

    if (customer == null)
    {
        Console.WriteLine("❌ Customer not found!");
        return;
    }

    Console.WriteLine("Leave empty to keep old value.");

    Console.Write($"Full name ({customer.FullName}): ");
    string fullName = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(fullName))
        customer.FullName = fullName;

    Console.Write($"Phone ({customer.PhoneNumber}): ");
    string phone = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(phone))
    {
        if (IsValidPhone(phone))
            customer.PhoneNumber = phone;
        else
            Console.WriteLine("⚠️ Invalid phone. Keeping old value.");
    }

    Console.Write($"Email ({customer.Email}): ");
    string email = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(email))
    {
        if (IsValidEmail(email))
            customer.Email = email;
        else
            Console.WriteLine("⚠️ Invalid email. Keeping old value.");
    }

    Console.Write($"Address ({customer.Address}): ");
    string address = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(address)) customer.Address = address;

    Console.Write($"Date of Birth ({UnixToDate(customer.DateOfBirth)}) (dd/MM/yyyy): ");
    string dobInput = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(dobInput))
    {
        var newDob = GetValidDobUnix(dobInput, allowEmpty: false);
        if (newDob != null)
            customer.DateOfBirth = newDob;
    }

    Console.Write($"VIP ({customer.IsVip}) (y/n): ");
    string vip = Console.ReadLine();
    if (vip.ToLower() == "y") customer.IsVip = true;
    if (vip.ToLower() == "n") customer.IsVip = false;

    var result = await client.UpdateAsync(customer);
    Console.WriteLine(result > 0 ? "✅ Updated successfully!" : "❌ Update failed.");
}
static async Task Delete(CustomersBaoTDQSoapServiceClient client)
{
    Console.Write("\nEnter ID to delete: ");
    int id = int.Parse(Console.ReadLine());

    var result = await client.DeleteAsync(id);

    Console.WriteLine(result > 0 ? "Deleted successfully!" : "Delete failed.");
}
static int? ConvertToUnix(string dateInput)
{
    if (DateTime.TryParse(dateInput, out var date))
    {
        return (int)((DateTimeOffset)date).ToUnixTimeSeconds();
    }
    return null;
}
static string GetRequiredString(string label)
{
    string input;
    do
    {
        Console.Write($"{label}: ");
        input = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(input))
            Console.WriteLine("❌ This field is required.");
    } while (string.IsNullOrWhiteSpace(input));
    return input;
}

static string GetValidPhone(string label)
{
    string phone;
    do
    {
        Console.Write($"{label}: ");
        phone = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(phone))
        {
            Console.WriteLine("❌ Phone number is required.");
            continue;
        }

        if (!IsValidPhone(phone))
        {
            Console.WriteLine("❌ Phone must be 9-11 digits and numeric.");
            continue;
        }

        return phone;
    } while (true);
}

static bool IsValidPhone(string phone)
{
    return phone.All(char.IsDigit) && phone.Length >= 9 && phone.Length <= 11;
}

static string GetValidEmail(string label)
{
    string email;
    do
    {
        Console.Write($"{label}: ");
        email = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(email))
        {
            Console.WriteLine("❌ Email is required.");
            continue;
        }

        if (IsValidEmail(email))
            return email;

        Console.WriteLine("❌ Invalid email format. Try again.");

    } while (true);
}

static bool IsValidEmail(string email)
{
    try
    {
        var mail = new System.Net.Mail.MailAddress(email);
        return true;
    }
    catch
    {
        return false;
    }
}

static int? GetValidDobUnix(string label, bool allowEmpty = false)
{
    while (true)
    {
        Console.Write($"{label} (dd/MM/yyyy): ");
        var dobInput = Console.ReadLine()?.Trim();

        if (allowEmpty && string.IsNullOrWhiteSpace(dobInput))
            return null;

        if (string.IsNullOrWhiteSpace(dobInput))
        {
            Console.WriteLine("❌ Date of Birth is required.");
            continue;
        }

        if (!DateTime.TryParseExact(dobInput, "dd/MM/yyyy",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out var dob))
        {
            Console.WriteLine("❌ Invalid format. Use dd/MM/yyyy (e.g., 05/12/2004).");
            continue;
        }

        if (dob > DateTime.Now)
        {
            Console.WriteLine("❌ Date of Birth cannot be in the future.");
            continue;
        }

        int age = DateTime.Now.Year - dob.Year;
        if (dob > DateTime.Now.AddYears(-age)) age--;

        if (age < 1 || age > 120)
        {
            Console.WriteLine("❌ Age must be between 1 and 120.");
            continue;
        }

        return (int)((DateTimeOffset)dob).ToUnixTimeSeconds();
    }
}

static string UnixToDate(int? unix)
{
    if (unix == null || unix <= 0) return "N/A";
    return DateTimeOffset.FromUnixTimeSeconds(unix.Value)
                         .ToLocalTime()
                         .ToString("dd/MM/yyyy");
}
