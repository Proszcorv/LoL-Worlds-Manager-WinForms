using System;
using System.Collections.Generic;

namespace SZOFT_ZH.Models;

public partial class Match
{
    public int MatchSk { get; set; }

    public int Team1Fk { get; set; }

    public int Team2Fk { get; set; }

    public string Score { get; set; } = null!;

    public string? Stage { get; set; }

    public DateOnly? MatchDate { get; set; }

    public virtual Team Team1FkNavigation { get; set; } = null!;

    public virtual Team Team2FkNavigation { get; set; } = null!;
}
