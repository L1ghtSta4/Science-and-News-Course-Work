using Science_and_News.Models.Enums;

namespace Science_and_News.Models;

public class PaginationArticlesModel
{
    public int Page { get; set; }
    public IEnumerable<Article> Articles { get; set; } = [];
    public int MaxPage { get; set; }
    public OrderType OrderType { get; set; } = OrderType.DateDescending;
}