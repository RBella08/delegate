class Bank
{
    public delegate void TransactionHandler(double amount);
    public event TransactionHandler OnDeposit;
    public event TransactionHandler OnWithDraw;
    public double Balance { get; private set; }

    public void Deposit(double amount)
    {
        Balance += amount;
        OnDeposit.Invoke(amount);
    }

    public void Withdraw(double amount)
    {
        if (amount <= Balance)
        {
            Balance -= amount;
            OnWithDraw.Invoke(amount);
        }
    }
}
