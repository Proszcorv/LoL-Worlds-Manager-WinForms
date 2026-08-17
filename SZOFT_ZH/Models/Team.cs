using System;
using System.Collections.Generic;

namespace SZOFT_ZH.Models;

public partial class Team
{
    public int TeamSk { get; set; }

    public string TeamCode { get; set; } = null!;

    public string Region { get; set; } = null!;

    public virtual ICollection<Match> MatchTeam1FkNavigations { get; set; } = new List<Match>();

    public virtual ICollection<Match> MatchTeam2FkNavigations { get; set; } = new List<Match>();

    public virtual ICollection<Player> Players { get; set; } = new List<Player>();
}
