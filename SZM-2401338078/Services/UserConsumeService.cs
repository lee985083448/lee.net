using SZM_2401338078.Data;
using SZM_2401338078.Models;
using Microsoft.EntityFrameworkCore;

namespace SZM_2401338078.Services
{
    public class UserConsumeService
    {
        private readonly AppDbContext _dbContext;

        public UserConsumeService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// 统计教职工指定年份的月度消费（总金额、消费次数）
        /// </summary>
        public List<UserMonthlyStatsDto> GetUserMonthlyStats(string workId, int year)
        {
            // 首先查找用户
            var user = _dbContext.Users.FirstOrDefault(u => u.WorkId == workId);
            if (user == null)
            {
                return Enumerable.Range(1, 12).Select(m => new UserMonthlyStatsDto { Month = m }).ToList();
            }

            // 使用LINQ进行月度统计
            var stats = from order in _dbContext.Orders
                        where order.CustomerName == user.Name 
                              && order.CreatedAt.Year == year
                        group order by new { Month = order.CreatedAt.Month } into monthGroup
                        select new UserMonthlyStatsDto
                        {
                            Month = monthGroup.Key.Month,
                            TotalConsume = monthGroup.Sum(o => o.Amount),
                            ConsumeCount = monthGroup.Count()
                        };

            // 补全1-12月（即使无消费也显示0）
            var result = Enumerable.Range(1, 12)
                .GroupJoin(
                    stats,
                    month => month,
                    stat => stat.Month,
                    (month, statGroup) => statGroup.FirstOrDefault() ?? new UserMonthlyStatsDto { Month = month }
                ).OrderBy(d => d.Month).ToList();

            return result;
        }
    }

    public class UserMonthlyStatsDto
    {
        public int Month { get; set; }
        public decimal TotalConsume { get; set; } = 0;
        public int ConsumeCount { get; set; } = 0;
    }
}