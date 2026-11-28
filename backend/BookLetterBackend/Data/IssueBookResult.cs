using System.ComponentModel.DataAnnotations.Schema;

namespace BookLetterBackend.Data;

/// <summary>
/// Результат процедури dbo.issueBook (SELECT @new_id AS lending_id).
/// </summary>
public class IssueBookResult
{
    [Column("lending_id")]
    public int LendingId { get; set; }
}
