using JiraStoryAutomation.template;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace JiraStoryAutomation.util
{
    public class UpdateTicketDetailsHelper
    {
        private ExcelHelper ExcelData = new ExcelHelper();

        public async Task<Dictionary<string, Dictionary<string, string>>> UpdateTickets(string filePath,string userName,string password)
        {
            var ticketDetails= ExcelData.ReadTicketDetails(filePath);

            foreach (var ticket in ticketDetails)
            {
                string ticketNo = ticket.Key;

                var payloadBuilder = new JiraPayload();

                var payload = payloadBuilder.BuildPayload(
                    assignee: ticket.Value["Assignee"],
                    ProductBA: ticket.Value["ProductBA"],
                    CodeReviewer: ticket.Value["CodeReviewer"],
                    Apo: ticket.Value["APO"],
                    FunctionalTester: ticket.Value["FunctionalTester"],
                    ProductOwner: ticket.Value["ProductOwner"],
                    TeamLead: ticket.Value["TeamLead"],
                    TestCaseReviewer: ticket.Value["TestCaseReviewer"],
                    OriginalEstimate: ticket.Value["OriginalEstimate"],
                    RemainingEstimate: ticket.Value["RemainingEstimate"]
                );

                await CallApi(ticketNo, payload,userName,password);
            }
            return ticketDetails;
        }

        private async Task CallApi(string ticketNo, JiraPayload payload,string userName,string password)
        {
            var jsonPayload = JsonConvert.SerializeObject(
                new { fields = payload.fields },
                Newtonsoft.Json.Formatting.Indented
            );

            using var client = new HttpClient();

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Basic",
                    Convert.ToBase64String(
                        Encoding.UTF8.GetBytes($"{userName}:{password}")
                    )
                );

            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json")
            );

            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            var response = await client.PutAsync(
                $"https://im-jira.internal.towerswatson.com/rest/api/2/issue/{ticketNo}",
                content
            );

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Jira update failed: {error}");
            }
        }
    }
}
