using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JiraStoryAutomation.template
{
    public class JiraPayload
    {
        public Dictionary<string, object> fields { get; set; } = new();

        public JiraPayload BuildPayload(
            string assignee,
            string ProductBA,
            string CodeReviewer,
            string Apo,
            string FunctionalTester,
            string ProductOwner,
            string TeamLead,
            string TestCaseReviewer,
            string OriginalEstimate,
            string RemainingEstimate)
        {
            var payload = new JiraPayload();

            payload.fields["assignee"] = new { name = assignee };

            payload.fields["customfield_33824"] = new { name = ProductBA };

            payload.fields["customfield_33832"] = new { name = CodeReviewer };

            payload.fields["customfield_33821"] = new[]
            {
                    new { name = Apo }
                };

            payload.fields["customfield_33724"] = new { name = FunctionalTester };

            payload.fields["customfield_33705"] = new[]
            {
                    new { name = ProductOwner }
                };

            payload.fields["customfield_33823"] = new { name = TeamLead };

            payload.fields["customfield_33829"] = new { name = TestCaseReviewer };

            payload.fields["timetracking"] = new
            {
                originalEstimate = OriginalEstimate,
                remainingEstimate = RemainingEstimate
            };

            return payload;
        }
    }

}
