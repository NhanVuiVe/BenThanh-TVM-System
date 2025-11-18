/* -- SQL Script for creating the Transaction Log table in MSSQL
*/
CREATE DATABASE MetroTicketingDB

CREATE TABLE [dbo].[TicketTransactions](
	[TransactionID] [int] IDENTITY(1,1) NOT NULL,
	[MachineID] [nvarchar](50) NOT NULL,
	[OriginStation] [nvarchar](100) NOT NULL,
	[DestinationStation] [nvarchar](100) NOT NULL,
	[FareAmount] [decimal](18, 2) NOT NULL,
	[PaymentMethod] [nvarchar](20) NOT NULL, -- 'CreditCard', 'Momo', 'VNPay'
	[PaymentStatus] [nvarchar](20) NOT NULL, -- 'Success', 'Failed'
	[TransactionTime] [datetime] NOT NULL DEFAULT(getdate()),
	[TicketBarcode] [nvarchar](255) NULL,    -- Stored only on success
 CONSTRAINT [PK_TicketTransactions] PRIMARY KEY CLUSTERED 
(
	[TransactionID] ASC
)
) ON [PRIMARY]
GO

SELECT * FROM TicketTransactions;