using System;
using System.Data.SqlClient; // Requires System.Data.SqlClient package

public class TicketTransaction
{
    public string MachineID { get; set; } = "BTM-001";
    public string OriginStation { get; set; } = "Ben Thanh";
    public string DestinationStation { get; set; }
    public decimal FareAmount { get; set; }
    public string PaymentMethod { get; set; }
    public string PaymentStatus { get; set; }
    public string TicketBarcode { get; set; }
}

// Service to handle business logic
public class TicketingService
{
    // Database connection string (replace with your MSSQL server details)
    private string connectionString = "Server=LAPTOP-ATEOGCBI\\SQLEXPRESS;Database=MetroTicketingDB;Integrated Security=True;";

    // Simulates calculating the fare
    public decimal CalculateFare(string destination)
    {
        // In a real system, this would look up a fare table
        Console.WriteLine($"Calculating fare for {destination}...");
        if (destination == "Opera House") return 12000m;
        if (destination == "Ba Son") return 15000m;
        return 10000m;
    }

    // Simulates processing the payment
    public bool ProcessPayment(string method, decimal amount)
     {
        Console.WriteLine($"Processing {amount:N0} VND via {method}...");
        // Simulate a successful payment
        System.Threading.Thread.Sleep(2000); // Wait 2 seconds
        if (method == "CreditCard" || method == "Momo")
        {
            Console.WriteLine("Payment Successful!");
            return true;
        }
Console.WriteLine("Payment Failed.");
return false;
    }

    // Simulates printing a ticket and generating a barcode
    public string PrintTicket()
{
    Console.WriteLine("Printing ticket...");
    string barcode = $"MRT-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
    Console.WriteLine($"Ticket Printed. Barcode: {barcode}");
    return barcode;
}

// This is the "Report" function - it saves the final transaction to the DB
public void SaveTransaction(TicketTransaction tx)
{
    Console.WriteLine("Saving transaction to database...");
    try
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            string sql = @"INSERT INTO TicketTransactions 
                             (MachineID, OriginStation, DestinationStation, FareAmount, PaymentMethod, PaymentStatus, TicketBarcode)
                             VALUES 
                             (@MachineID, @OriginStation, @DestinationStation, @FareAmount, @PaymentMethod, @PaymentStatus, @TicketBarcode)";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MachineID", tx.MachineID);
                cmd.Parameters.AddWithValue("@OriginStation", tx.OriginStation);
                cmd.Parameters.AddWithValue("@DestinationStation", tx.DestinationStation);
                cmd.Parameters.AddWithValue("@FareAmount", tx.FareAmount);
                cmd.Parameters.AddWithValue("@PaymentMethod", tx.PaymentMethod);
                cmd.Parameters.AddWithValue("@PaymentStatus", tx.PaymentStatus);
                cmd.Parameters.AddWithValue("@TicketBarcode", (object)tx.TicketBarcode ?? DBNull.Value); // Handle null

                int rowsAffected = cmd.ExecuteNonQuery();
                Console.WriteLine($"Database report complete. {rowsAffected} row(s) inserted.");
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"!! FAILED TO SAVE TRANSACTION: {ex.Message}");
    }
}
}

// Main program to run the demo
public class Program
{
    public static void Main(string[] args)
    {
        TicketingService service = new TicketingService();
        TicketTransaction tx = new TicketTransaction();

        // --- 1. Form for Inputs ---
        Console.WriteLine("--- Welcome to BenThanh Metro TVM ---");
        Console.WriteLine("Available Destinations: [1] Opera House, [2] Ba Son");
        Console.Write("Select destination: ");
        string destChoice = Console.ReadLine();
        tx.DestinationStation = (destChoice == "1") ? "Opera House" : "Ba Son";

        tx.FareAmount = service.CalculateFare(tx.DestinationStation);
        Console.WriteLine($"Total Fare: {tx.FareAmount:N0} VND");

        Console.WriteLine("Select Payment: [1] CreditCard, [2] Momo");
        Console.Write("Select payment method: ");
        string paymentChoice = Console.ReadLine();
        tx.PaymentMethod = (paymentChoice == "1") ? "CreditCard" : "Momo";

        // --- 2. Process ---
        bool paymentSuccess = service.ProcessPayment(tx.PaymentMethod, tx.FareAmount);

        // --- 3. Report for Output ---
        if (paymentSuccess)
        {
            tx.PaymentStatus = "Success";
            tx.TicketBarcode = service.PrintTicket();
            Console.WriteLine("--- Transaction Complete. Please take your ticket. ---");
        }
        else
        {
            tx.PaymentStatus = "Failed";
            tx.TicketBarcode = null;
            Console.WriteLine("--- Transaction Failed. ---");
        }

        // Save the result (success or fail) to the database
        service.SaveTransaction(tx);
    }
}