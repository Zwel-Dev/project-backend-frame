using EpicWorld.Domain.Attributes;

namespace EpicWorld.Domain.Enums
{
  public enum UserRole
  {
    [StringValue("Admin")]
    Admin,

    [StringValue("System Admin")]
    SysAdmin,

    [StringValue("Ticket User")]
    TicketUser,

    [StringValue("Ticket Agent")]
    TicketAgent
  }
}
