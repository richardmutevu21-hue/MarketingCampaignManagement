Public Class Form1
    ' ==========================================
    ' LOGIN AND USER ACCOUNT VARIABLES
    ' ==========================================

    Dim username As String
    Dim password As String
    Dim emailAddress As String
    Dim phoneNumber As String
    Dim userId As Integer
    Dim isLoggedIn As Boolean

    ' ==========================================
    ' CAMPAIGN MANAGEMENT VARIABLES
    ' ==========================================

    Dim campaignId As Integer
    Dim campaignName As String
    Dim campaignChannel As String
    Dim campaignStatus As String
    Dim campaignStartDate As Date
    Dim campaignEndDate As Date
    Dim campaignBudget As Decimal

    ' ==========================================
    ' TARGET CUSTOMER VARIABLES
    ' ==========================================

    Dim targetCustomerGroup As String
    Dim targetAgeMin As Integer
    Dim targetAgeMax As Integer
    Dim targetLocation As String
    Dim targetInterest As String
    Dim targetAudienceSize As Integer

    ' ==========================================
    ' BUDGET MANAGEMENT VARIABLES
    ' ==========================================

    Dim totalBudget As Decimal
    Dim allocatedBudget As Decimal
    Dim remainingBudget As Decimal
    Dim actualSpent As Decimal
    Dim budgetUtilization As Double

    ' ==========================================
    ' LEAD MANAGEMENT VARIABLES
    ' ==========================================

    Dim leadId As Integer
    Dim leadName As String
    Dim leadEmail As String
    Dim leadPhone As String
    Dim leadSource As String
    Dim leadStatus As String
    Dim leadScore As Integer

    ' ==========================================
    ' CAMPAIGN RESULTS VARIABLES
    ' ==========================================

    Dim impressions As Integer
    Dim clicks As Integer
    Dim leadsGenerated As Integer
    Dim conversions As Integer
    Dim revenueGenerated As Decimal
    Dim conversionRate As Double
    Dim costPerLead As Decimal
    Dim campaignIsActive As Boolean
End Class