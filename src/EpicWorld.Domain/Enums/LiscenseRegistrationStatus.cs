namespace EpicWorld.Domain.Enums
{
    public enum LiscenseRegistrationStatus
    {
        UnVerified = 1, //registered but not verify otp
        Verified = 2, //otp verified but haven't set up the password
        RegistrationCompleted = 7 //all registration steps completed
    }
}
