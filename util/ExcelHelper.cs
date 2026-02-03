using OfficeOpenXml;
using System.ComponentModel;
using System.Diagnostics.Metrics;

public  class ExcelHelper
{
    public Dictionary<string, Dictionary<string, string>> ReadTicketDetails(string filePath)
    {
        var result = new Dictionary<string, Dictionary<string, string>>();

        ExcelPackage.License.SetNonCommercialPersonal("WTW");
        using var package = new ExcelPackage(new FileInfo(filePath));
        var sheet = package.Workbook.Worksheets[0];

        int row = 2; // header in row 1 hence value starts from row 2

        while (!string.IsNullOrWhiteSpace(sheet.Cells[row, 1].Text))
        {
            string valticketNo = sheet.Cells[row, 1].Text.Trim();
            string valassignee = sheet.Cells[row, 2].Text.Trim();
            string valProductBA = sheet.Cells[row, 3].Text.Trim();
            string valOriginalEstimate = sheet.Cells[row, 4].Text.Trim();
            string valRemainingEstimate = sheet.Cells[row, 5].Text.Trim();
            string valCodeReviewer = sheet.Cells[row, 6].Text.Trim();
            string valAPO = sheet.Cells[row, 7].Text.Trim();
            string valFunctionalTester = sheet.Cells[row, 6].Text.Trim();
            string valProductOwner = sheet.Cells[row, 9].Text.Trim();
            string valTeamLead = sheet.Cells[row, 10].Text.Trim();
            string valTestCaseReviewer = sheet.Cells[row, 11].Text.Trim();

            if (!result.ContainsKey(valticketNo))
            {
                result[valticketNo] = new Dictionary<string, string>();
            }

            result[valticketNo]["Assignee"] = valassignee;
            result[valticketNo]["ProductBA"] = valProductBA;
            result[valticketNo]["OriginalEstimate"] = valOriginalEstimate;
            result[valticketNo]["RemainingEstimate"] = valRemainingEstimate;
            result[valticketNo]["CodeReviewer"] = valCodeReviewer;
            result[valticketNo]["APO"] = valAPO;
            result[valticketNo]["FunctionalTester"] = valFunctionalTester;
            result[valticketNo]["ProductOwner"] = valProductOwner;
            result[valticketNo]["TeamLead"] = valTeamLead;
            result[valticketNo]["TestCaseReviewer"] = valTestCaseReviewer;


            row++;
        }

        return result;
    }
}
