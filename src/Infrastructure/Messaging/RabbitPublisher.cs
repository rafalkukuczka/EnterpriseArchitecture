using System.Text;
using RabbitMQ.Client;

namespace Infrastructure.Messaging;

public class RabbitPublisher
{
    private readonly IConnection _connection;

    public RabbitPublisher(IConnection connection)
    {
        _connection = connection;
    }

    public void Publish(string exchange, string routingKey, string payload)
    {
        using var channel = _connection.CreateModel();
        channel.ExchangeDeclare(exchange, ExchangeType.Topic, durable: true);

        var body = Encoding.UTF8.GetBytes(payload);
        var properties = channel.CreateBasicProperties();
        properties.Persistent = true;

        channel.BasicPublish(exchange, routingKey, properties, body);
    }
}
