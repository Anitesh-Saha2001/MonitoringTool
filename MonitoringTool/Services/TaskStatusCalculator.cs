using MonitoringTool.Models;
using System;

namespace MonitoringTool.Services
{
    public static class TaskStatusCalculator
    {
        /// <summary>
        /// Computes the runtime status of a task.
        /// For now we only support identifying "Missed" or keeping current status.
        /// Missed = Pending task where LastChecked < today AND should have run today.
        /// (We keep it simple until missed-cron logic is added)
        /// </summary>
        public static void ComputeStatus(
            DateTime? lastLogDate,
            int latestStatus,
            string cron,
            out int computedStatus)
        {
            computedStatus = latestStatus;

            // If Completed → nothing to do
            if (latestStatus == TaskLogStatus.Completed)
                return;

            // If unknown log time → keep pending
            if (!lastLogDate.HasValue)
            {
                computedStatus = latestStatus;
                return;
            }

            DateTime last = lastLogDate.Value;
            DateTime today = DateTime.Today;

            // Simple missed logic:
            // If it is still Pending and the last log date is older than today → Mark as Missed (4)
            if (latestStatus == TaskLogStatus.Pending && last.Date < today)
            {
                computedStatus = TaskLogStatus.Missed;  // we define Missed = 4
                return;
            }

            // otherwise keep original
            computedStatus = latestStatus;
        }
    }
}
