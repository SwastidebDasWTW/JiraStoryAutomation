using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JiraStoryAutomation.util;

namespace JiraStoryAutomation.src
{
    public class EditJiraTicket
    {
        public static string _filePath="TestData.xlsx";
        public static async Task<Dictionary<string, Dictionary<string, string>>> EditTicket(string userName, string password)
        { 
            return await new UpdateTicketDetailsHelper().UpdateTickets(_filePath,userName,password);
        }
    }
}
