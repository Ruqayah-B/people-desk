/* The answer to the Submit error. Try to find it with Error trace first.

   The message looks like a C# error, but the form is only where it shows up.
   The employee's carried-over days expired yesterday, so this SELECT finds no
   row and @Days stays NULL. The balance then becomes NULL, and the form cannot
   turn NULL into a number.

   ISNULL inside the SELECT would not help: with no row, nothing is assigned. */
USE PeopleDeskDemo;
GO
ALTER PROCEDURE dbo.usp_Employee_GetCarriedDays
    @EmployeeId INT,
    @Days       DECIMAL(5,1) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT @Days = Days
    FROM   dbo.CarriedDays
    WHERE  EmployeeId = @EmployeeId
      AND  ValidTo >= CAST(GETDATE() AS DATE);

    SET @Days = ISNULL(@Days, 0);
END
GO
PRINT 'Fixed. Submit the request again.';
GO
