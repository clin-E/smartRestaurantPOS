Imports System.IO

Public Module AppPaths
    Public ReadOnly SalesLog As String = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        "SmartRestaurantPOS", "sales_log.csv")
End Module