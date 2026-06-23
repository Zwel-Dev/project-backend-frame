using EpicWorld.Domain.Attributes;

namespace EpicWorld.Domain.Enums
{
    public enum MailCode
    {
        #region New Code Numbers
        [StringValue("E-0003")]
        SendTicketToContact,

        [StringValue("E-0004")]
        SendTicketToProjectOwner,

        [StringValue("E-0005")]
        SendTicketToAssignedAgent,

        [StringValue("E-0006")]
        SendTicketStatusChange,

        [StringValue("E-0007")]
        SendTicketAssignment,

        [StringValue("E-0008")]
        SendTicketActivityNotification,

        // Task Mail Code
        [StringValue("E-0009")]
        SendTaskToContact,

        [StringValue("E-0011")]
        SendTaskToProjectOwner,

        [StringValue("E-0012")]
        SendTaskToAssignedAgent,

        [StringValue("E-0013")]
        SendTaskStatusChange,

        [StringValue("E-0010")]
        SendTaskAssignment,

        [StringValue("E-0014")]
        SendTaskActivityNotification,

        [StringValue("E-0018")]
        SendTicketingUserLogin,

        [StringValue("E-0019")]
        SendPasswordRecovery,
        #endregion

        #region user login mail
        [StringValue("ETA0002")]
        SendUserLogin,
        #endregion user login mail

        #region confirmation code mail
        [StringValue("ETA0003")]
        ConfirmationCode,
        #endregion confirmation code mail

        #region allow mobile user mail
        [StringValue("ETA0004")]
        AllowMobileCode,
        #endregion allow mobile user mail

        #region employee onboarding mail
        [StringValue("ETA0005")]
        EmployeeOnboardingCode,
        #endregion employee onboarding mail

        #region salary payslip mail
        [StringValue("ETA0006")]
        SalaryPayslipCode,
        #endregion salary payslip mail

        #region mfa otp code mail
        [StringValue("ETA0007")]
        MfaOtpCode,
        #endregion mfa otp code mail

        #region new register sbs mail
        [StringValue("ETA0008")]
        NewRegisterCode,
        #endregion new register sbs mail

        #region system maintenance alert mail
        [StringValue("ETA0009")]
        MaintenanceAlertCode,
        #endregion system maintenance alert mail

        #region smspoh balance alert mail
        [StringValue("ETA0010")]
        SmsPohBalanceAlert,
        #endregion smspoh balance alert mail

        #region coupon invitation mail
        [StringValue("ETA0011")]
        CouponInvitationCode,
        #endregion coupon invitation mail

    }
}
