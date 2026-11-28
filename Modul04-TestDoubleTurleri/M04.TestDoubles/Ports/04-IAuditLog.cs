namespace M04.TestDoubles.Ports;

public interface IAuditLog
{
    void Write(string message);
}
