using System;
using System.Collections.Generic;

namespace SZOFT_ZH.Models;

public partial class Player
{
    public int PlayerSk { get; set; }

    public string Ign { get; set; } = null!;

    public string Role { get; set; } = null!;

    public int TeamFk { get; set; }

    public virtual Team TeamFkNavigation { get; set; } = null!;
}
