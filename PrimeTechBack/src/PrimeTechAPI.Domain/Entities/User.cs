using PrimeTechAPI.Domain.Enums;

namespace PrimeTechAPI.Domain.Entities;

public class User
{
    private User() { }

    public int Id { get; private set; }
    public string Name { get; private set; }
    public string LastName { get; private set; }
    public string Email { get; private set; }
    public string Password { get; private set; }
    public string? AvatarUrl { get; private set; }
    public decimal Balance { get; private set; }
    public decimal TotalSpent { get; private set; }
    public int PurchaseCount { get; private set; }
    public int PurchasesBeforeDiscount { get; private set; }

    public bool IsVerified { get; private set; }
    public string? EmailVerificationCode { get; private set; }
    public string? PasswordResetCode { get; private set; }
    public DateTime? PasswordResetCodeExpiry { get; private set; }

    public UserRole Role { get; private set; }

    // Navigation properties
    public ICollection<Order> Orders { get; private set; } = new List<Order>();
    public Cart Cart { get; private set; }

    public static User Create(
        string name,
        string lastName,
        string email,
        string password,
        UserRole role = UserRole.USER)
    {
        return new User
        {
            Name = name,
            LastName = lastName,
            Email = email,
            Password = password,
            AvatarUrl = null,
            Role = role,
            Balance = 0,
            TotalSpent = 0,
            PurchaseCount = 0,
            PurchasesBeforeDiscount = 0,
            IsVerified = false
        };
    }

    public void SetVerificationCode(string code)
    {
        EmailVerificationCode = code;
    }

    public void Verify()
    {
        IsVerified = true;
        EmailVerificationCode = null;
    }
    public void UpdateProfile(string name, string lastName)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be empty");
        if (string.IsNullOrWhiteSpace(lastName)) throw new ArgumentException("Last name cannot be empty");

        Name = name;
        LastName = lastName;
    }

    public void ChangeRole(UserRole newRole)
    {
        Role = newRole;
    }

    public void UpdateAvatar(string? avatarUrl)
    {
        AvatarUrl = avatarUrl;
    }

    public void UpdatePassword(string hashedPassword)
    {
        if (string.IsNullOrWhiteSpace(hashedPassword)) throw new ArgumentException("Password cannot be empty");
        Password = hashedPassword;
    }

    public bool HasLoyaltyDiscount()
    {
        return PurchasesBeforeDiscount >= 10;
    }

    public void CompletePurchase(decimal orderAmount)
    {
        if (orderAmount < 0)
            throw new ArgumentException("Order amount cannot be negative");

        if (Balance < orderAmount)
            throw new InvalidOperationException("Insufficient balance");

        TotalSpent += orderAmount;
        PurchaseCount++;
        Balance -= orderAmount;

        if (HasLoyaltyDiscount())
            PurchasesBeforeDiscount = 1;
        else
            PurchasesBeforeDiscount++;
    }

    public void CompletePurchaseWithCash(decimal orderAmount)
    {
        if (orderAmount < 0)
            throw new ArgumentException("Order amount cannot be negative");

        TotalSpent += orderAmount;
        PurchaseCount++;

        if (HasLoyaltyDiscount())
            PurchasesBeforeDiscount = 1;
        else
            PurchasesBeforeDiscount++;
    }



    public void updateBalance(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.");

        Balance += amount;
    }

    public void Update(
        string? firstName,
        string? lastName,
        string? email,
        string? avatarUrl,
        UserRole? role)
    {
        if (!string.IsNullOrWhiteSpace(firstName))
            Name = firstName;

        if (!string.IsNullOrWhiteSpace(lastName))
            LastName = lastName;

        if (!string.IsNullOrWhiteSpace(email))
            Email = email;

        if (!string.IsNullOrWhiteSpace(avatarUrl))
            AvatarUrl = avatarUrl;

        if (role.HasValue)
            Role = role.Value;
    }
    public void RefundBalance(decimal amount)
    {
        Balance += amount;
        TotalSpent -= amount;
        PurchaseCount--;
    }

    public void SetPasswordResetCode(string code)
    {
        PasswordResetCode = code;
        PasswordResetCodeExpiry = DateTime.UtcNow.AddMinutes(15);
    }

    public void ClearPasswordResetCode()
    {
        PasswordResetCode = null;
        PasswordResetCodeExpiry = null;
    }

    public void ChangePassword(string hashedPassword)
    {
        Password = hashedPassword;
    }
}