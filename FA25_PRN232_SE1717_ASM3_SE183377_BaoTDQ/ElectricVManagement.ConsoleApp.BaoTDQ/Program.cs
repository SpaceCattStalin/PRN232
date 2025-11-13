//using ElectricVManagement.ConsoleApp.BaoTDQ.Protos;
//using Grpc.Net.Client;
//using System.Text;

//Console.OutputEncoding = Encoding.UTF8;


//var channel = GrpcChannel.ForAddress("https://localhost:7218");

//var grpcClient = new CustomersBaoTdqGRPC.CustomersBaoTdqGRPCClient(channel);

//Console.WriteLine("----- Call GetAllAsync -----");
//var customersResponse = await grpcClient.GetAllAsyncAsync(new EmptyRequest());

//if (customersResponse != null && customersResponse.Items.Count > 0)
//{
//    foreach (var c in customersResponse.Items)
//    {
//        Console.WriteLine($"ID: {c.CustomerBaoTdqid}");
//        Console.WriteLine($"Name: {c.FullName}");
//        Console.WriteLine($"Email: {c.Email}");
//        Console.WriteLine($"Phone: {c.PhoneNumber}");
//        Console.WriteLine($"Address: {c.Address}");
//        Console.WriteLine($"DOB (Unix): {ToDateTimeString(c.DateOfBirth)}");
//        Console.WriteLine($"VIP: {c.IsVip}");
//        Console.WriteLine($"Total Spent: {c.TotalSpent}");
//        Console.WriteLine($"CreatedAt: {ToDateTimeString(c.CreatedAt)}");
//        Console.WriteLine($"UpdatedAt: {ToDateTimeString(c.UpdatedAt)}");
//        Console.WriteLine($"SalesConsultantId: {c.SalesConsultantId}");
//        Console.WriteLine("-----------------------------------");
//    }
//}
//else
//{
//    Console.WriteLine("No customers found.");
//}

//Console.WriteLine("----- Call GetByIdAsync -----");
//Console.Write("Input Id to get detail: ");
//var input = Console.ReadLine();
//var customerResponse = await grpcClient.GetByIdAsyncAsync(
//    new CustomerBaoTdqGrpcIdRequest { Id = int.Parse(input) });

//if (customerResponse != null)
//{
//    Console.WriteLine($"ID: {customerResponse.CustomerBaoTdqid}");
//    Console.WriteLine($"Name: {customerResponse.FullName}");
//    Console.WriteLine($"Email: {customerResponse.Email}");
//    Console.WriteLine($"Phone: {customerResponse.PhoneNumber}");
//    Console.WriteLine($"Address: {customerResponse.Address}");
//    Console.WriteLine($"DOB: {ToDateTimeString(customerResponse.DateOfBirth)}");
//    Console.WriteLine($"VIP: {customerResponse.IsVip}");
//    Console.WriteLine($"Total Spent: {customerResponse.TotalSpent}");
//    Console.WriteLine($"CreatedAt: {ToDateTimeString(customerResponse.CreatedAt)}");
//    Console.WriteLine($"UpdatedAt: {ToDateTimeString(customerResponse.UpdatedAt)}");
//    Console.WriteLine($"SalesConsultantId: {customerResponse.SalesConsultantId}");
//    Console.WriteLine("-----------------------------------");
//}



////Console.WriteLine("----- Call CreateAsync -----");
////Console.Write("Full Name: ");
////var fullName = Console.ReadLine();

////Console.Write("Phone Number: ");
////var phoneNumber = Console.ReadLine();

////Console.Write("Email: ");
////var email = Console.ReadLine();

////Console.Write("Address: ");
////var address = Console.ReadLine();

////// Ask for DOB as yyyy-MM-dd and convert to Unix timestamp
////Console.Write("Date of Birth (yyyy-MM-dd): ");
////var dobInput = Console.ReadLine();
////int dateOfBirthUnix = 0;
////if (DateTime.TryParse(dobInput, out var dob))
////{
////    dateOfBirthUnix = (int)new DateTimeOffset(dob).ToUnixTimeSeconds();
////}

////Console.Write("Is VIP (y/n): ");
////var isVipInput = Console.ReadLine();
////bool isVip = isVipInput?.ToLower() == "y";

////Console.Write("Sales Consultant Id: ");
////var salesConsultantId = int.Parse(Console.ReadLine() ?? "0");

//// Build request
////var createRequest = new CustomersBaoTdqGrpcCreateRequest
////{
////    FullName = fullName,
////    PhoneNumber = phoneNumber,
////    Email = email,
////    Address = address,
////    DateOfBirth = dateOfBirthUnix,
////    IsVip = isVip,
////    SalesConsultantId = salesConsultantId
////};

////// Call gRPC
////var createResponse = await grpcClient.CreateAsyncAsync(createRequest);

////// Print result
////Console.WriteLine($"Result: {createResponse.Result}, Message: {createResponse.Message}");


//Console.WriteLine("----- Call UpdateAsync -----");
//Console.Write("Customer ID to update: ");
//var updateId = int.Parse(Console.ReadLine() ?? "0");

//Console.Write("Full Name: ");
//var updateFullName = Console.ReadLine();

//Console.Write("Phone Number: ");
//var updatePhone = Console.ReadLine();

//Console.Write("Email: ");
//var updateEmail = Console.ReadLine();

//Console.Write("Address: ");
//var updateAddress = Console.ReadLine();

//Console.Write("Date of Birth (yyyy-MM-dd): ");
//var updateDobInput = Console.ReadLine();
//int updateDobUnix = 0;
//if (DateTime.TryParse(updateDobInput, out var updateDob))
//{
//    updateDobUnix = (int)new DateTimeOffset(updateDob).ToUnixTimeSeconds();
//}

//Console.Write("Is VIP (y/n): ");
//var updateVipInput = Console.ReadLine();
//bool updateIsVip = updateVipInput?.ToLower() == "y";

//Console.Write("Total Spent: ");
//double updateTotalSpent = double.Parse(Console.ReadLine() ?? "0");

//Console.Write("Sales Consultant Id: ");
//var updateSalesId = int.Parse(Console.ReadLine() ?? "0");

//// Build request
//var updateRequest = new CustomersBaoTdqGrpcUpdateRequest
//{
//    CustomerBaoTDQid = updateId,
//    FullName = updateFullName,
//    PhoneNumber = updatePhone,
//    Email = updateEmail,
//    Address = updateAddress,
//    DateOfBirth = updateDobUnix,
//    IsVip = updateIsVip,
//    TotalSpent = updateTotalSpent,
//    SalesConsultantId = updateSalesId
//};

//var updateResponse = await grpcClient.UpdateAsyncAsync(updateRequest);
//Console.WriteLine($"Result: {updateResponse.Result}, Message: {updateResponse.Message}");

//Console.WriteLine("----- Call DeleteAsync -----");
//Console.Write("Customer ID to delete: ");
//var deleteId = int.Parse(Console.ReadLine() ?? "0");

//var deleteRequest = new CustomerBaoTdqGrpcIdRequest { Id = deleteId };

//var deleteResponse = await grpcClient.DeleteAsyncAsync(deleteRequest);
//Console.WriteLine($"Result: {deleteResponse.Result}, Message: {deleteResponse.Message}");


//static string ToDateTimeString(int unixSeconds)
//{
//    if (unixSeconds <= 0) return "N/A"; // handle null/invalid
//    return DateTimeOffset.FromUnixTimeSeconds(unixSeconds)
//                         .ToLocalTime() // convert to your local timezone
//                         .ToString("dd/MM/yyyy HH:mm:ss");
//}
using ElectricVManagement.ConsoleApp.BaoTDQ.Protos;
using Grpc.Net.Client;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

var channel = GrpcChannel.ForAddress("https://localhost:7218");
var grpcClient = new CustomersBaoTdqGRPC.CustomersBaoTdqGRPCClient(channel);

while (true)
{
    Console.WriteLine("\n============ gRPC CUSTOMER MANAGEMENT ============");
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
            await GetAll(grpcClient);
            break;
        case "2":
            await GetById(grpcClient);
            break;
        case "3":
            await Create(grpcClient);
            break;
        case "4":
            await Update(grpcClient);
            break;
        case "5":
            await Delete(grpcClient);
            break;
        case "6":
            Console.WriteLine("Bye!");
            return;
        default:
            Console.WriteLine("Invalid choice! Try again.");
            break;
    }
}

static async Task GetAll(CustomersBaoTdqGRPC.CustomersBaoTdqGRPCClient grpcClient)
{
    Console.WriteLine("\n>>> Get All Customers");

    var customersResponse = await grpcClient.GetAllAsyncAsync(new EmptyRequest());

    if (customersResponse == null || customersResponse.Items.Count == 0)
    {
        Console.WriteLine("No customers found.");
        return;
    }

    foreach (var c in customersResponse.Items)
    {
        Console.WriteLine(
            $"ID: {c.CustomerBaoTdqid,-5} " +
            $"Name: {c.FullName,-20} " +
            $"Phone: {c.PhoneNumber,-15} " +
            $"Email: {c.Email,-25} " +
            $"VIP: {(c.IsVip ? "Yes" : "No"),-5} " +
            $"Consultant: {c.SalesConsultant.Fullname,-20} " +
            $"Total: {c.TotalSpent:N0}₫"
        );
    }
}

static async Task GetById(CustomersBaoTdqGRPC.CustomersBaoTdqGRPCClient grpcClient)
{
    Console.Write("\nEnter ID: ");
    int id = int.Parse(Console.ReadLine());

    var customerResponse = await grpcClient.GetByIdAsyncAsync(new CustomerBaoTdqGrpcIdRequest { Id = id });

    if (customerResponse == null)
    {
        Console.WriteLine("Customer not found!");
        return;
    }

    Console.WriteLine($"ID: {customerResponse.CustomerBaoTdqid}");
    Console.WriteLine($"Name: {customerResponse.FullName}");
    Console.WriteLine($"Email: {customerResponse.Email}");
    Console.WriteLine($"Phone: {customerResponse.PhoneNumber}");
    Console.WriteLine($"Address: {customerResponse.Address}");
    Console.WriteLine($"DOB: {ToDateTimeString(customerResponse.DateOfBirth)}");
    Console.WriteLine($"VIP: {customerResponse.IsVip}");
    Console.WriteLine($"Total Spent: {customerResponse.TotalSpent}");
    Console.WriteLine($"CreatedAt: {ToDateTimeString(customerResponse.CreatedAt)}");
    Console.WriteLine($"UpdatedAt: {ToDateTimeString(customerResponse.UpdatedAt)}");
    Console.WriteLine($"SalesConsultantId: {customerResponse.SalesConsultantId}");
    Console.WriteLine($"SalesConsultantName: {customerResponse.SalesConsultant.Fullname}");
}

static async Task Create(CustomersBaoTdqGRPC.CustomersBaoTdqGRPCClient grpcClient)
{
    Console.WriteLine("\n>>> Create New Customer");

    var fullName = GetRequiredString("Full Name");
    var phone = GetValidPhone("Phone Number");
    var email = GetValidEmail("Email");

    Console.Write("Address: ");
    var address = Console.ReadLine();

    int dateOfBirthUnix = GetValidDobUnix("Date of Birth");

    Console.Write("Is VIP (y/n): ");
    bool isVip = Console.ReadLine()?.ToLower() == "y";

    Console.Write("Sales Consultant Id: ");
    var salesConsultantId = int.Parse(Console.ReadLine() ?? "0");

    var createRequest = new CustomersBaoTdqGrpcCreateRequest
    {
        FullName = fullName,
        PhoneNumber = phone,
        Email = email,
        Address = address,
        DateOfBirth = dateOfBirthUnix,
        IsVip = isVip,
        SalesConsultantId = salesConsultantId
    };

    var createResponse = await grpcClient.CreateAsyncAsync(createRequest);
    Console.WriteLine($"✅ Result: {createResponse.Result}, Message: {createResponse.Message}");
}
static async Task Update(CustomersBaoTdqGRPC.CustomersBaoTdqGRPCClient grpcClient)
{
    Console.Write("\nCustomer ID to update: ");
    var updateId = int.Parse(Console.ReadLine() ?? "0");

    var existing = await grpcClient.GetByIdAsyncAsync(new CustomerBaoTdqGrpcIdRequest { Id = updateId });

    if (existing == null)
    {
        Console.WriteLine("❌ Customer not found!");
        return;
    }

    Console.WriteLine("Leave empty to keep old value.");

    Console.Write($"Full Name ({existing.FullName}): ");
    var fullName = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(fullName)) existing.FullName = fullName;

    Console.Write($"Phone Number ({existing.PhoneNumber}): ");
    var phone = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(phone))
    {
        if (phone.All(char.IsDigit) && phone.Length is >= 9 and <= 11)
            existing.PhoneNumber = phone;
        else
            Console.WriteLine("⚠️ Invalid phone. Keeping old value.");
    }

    Console.Write($"Email ({existing.Email}): ");
    var email = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(email))
    {
        try
        {
            var mail = new System.Net.Mail.MailAddress(email);
            existing.Email = email;
        }
        catch
        {
            Console.WriteLine("⚠️ Invalid email format. Keeping old value.");
        }
    }

    Console.Write($"Address ({existing.Address}): ");
    var address = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(address)) existing.Address = address;

    Console.Write($"VIP ({existing.IsVip}) (y/n): ");
    var vip = Console.ReadLine();
    if (vip.ToLower() == "y") existing.IsVip = true;
    if (vip.ToLower() == "n") existing.IsVip = false;

    Console.Write($"Date of Birth ({ToDateTimeString(existing.DateOfBirth)}) (yyyy-MM-dd): ");
    var dobInput = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(dobInput))
    {
        if (!DateTime.TryParse(dobInput, out var dob))
            Console.WriteLine("⚠️ Invalid date format. Keeping old value.");
        else if (dob > DateTime.Now)
            Console.WriteLine("⚠️ DOB cannot be in future. Keeping old value.");
        else
        {
            int age = DateTime.Now.Year - dob.Year;
            if (dob > DateTime.Now.AddYears(-age)) age--;

            if (age < 1 || age > 120)
                Console.WriteLine("⚠️ Age must be 1-120. Keeping old value.");
            else
                existing.DateOfBirth = (int)new DateTimeOffset(dob).ToUnixTimeSeconds();
        }
    }

    var updateRequest = new CustomersBaoTdqGrpcUpdateRequest
    {
        CustomerBaoTDQid = existing.CustomerBaoTdqid,
        FullName = existing.FullName,
        PhoneNumber = existing.PhoneNumber,
        Email = existing.Email,
        Address = existing.Address,
        DateOfBirth = existing.DateOfBirth,
        IsVip = existing.IsVip,
        TotalSpent = existing.TotalSpent,
        SalesConsultantId = existing.SalesConsultantId
    };

    var updateResponse = await grpcClient.UpdateAsyncAsync(updateRequest);
    Console.WriteLine($"✅ Result: {updateResponse.Result}, Message: {updateResponse.Message}");
}


static async Task Delete(CustomersBaoTdqGRPC.CustomersBaoTdqGRPCClient grpcClient)
{
    Console.Write("\nCustomer ID to delete: ");
    var deleteId = int.Parse(Console.ReadLine() ?? "0");

    var deleteResponse = await grpcClient.DeleteAsyncAsync(new CustomerBaoTdqGrpcIdRequest { Id = deleteId });
    Console.WriteLine($"Result: {deleteResponse.Result}, Message: {deleteResponse.Message}");
}

static string ToDateTimeString(int unixSeconds)
{
    if (unixSeconds <= 0) return "N/A";
    return DateTimeOffset.FromUnixTimeSeconds(unixSeconds)
                         .ToLocalTime()
                         .ToString("dd/MM/yyyy HH:mm:ss");
}
static string GetRequiredString(string label)
{
    string input;
    do
    {
        Console.Write($"{label}: ");
        input = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(input))
            Console.WriteLine("❌ This field is required. Please enter again.");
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

        if (!phone.All(char.IsDigit))
        {
            Console.WriteLine("❌ Phone must be numeric.");
            continue;
        }

        if (phone.Length < 9 || phone.Length > 11)
        {
            Console.WriteLine("❌ Phone must be between 9-11 digits.");
            continue;
        }

        return phone;

    } while (true);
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

        try
        {
            var mail = new System.Net.Mail.MailAddress(email);
            return email;
        }
        catch
        {
            Console.WriteLine("❌ Invalid email format. Try again.");
        }

    } while (true);
}

static int GetValidDobUnix(string label)
{
    while (true)
    {
        Console.Write($"{label} (yyyy-MM-dd): ");
        var dobInput = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(dobInput))
        {
            Console.WriteLine("❌ Date of Birth is required.");
            continue;
        }

        // Strict format
        if (!DateTime.TryParseExact(dobInput, "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out var dob))
        {
            Console.WriteLine("❌ Invalid date format. Use exactly yyyy-MM-dd (e.g., 2004-12-05).");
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
