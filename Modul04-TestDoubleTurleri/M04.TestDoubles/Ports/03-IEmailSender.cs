namespace M04.TestDoubles.Ports;

public interface IEmailSender
{
    void SendOrderConfirmation(string toAddress, string orderNumber);
}
