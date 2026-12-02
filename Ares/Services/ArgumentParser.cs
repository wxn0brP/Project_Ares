namespace Ares;

internal sealed class ArgumentParser
{
    private readonly Dictionary<string, object> _values = new(StringComparer.Ordinal);

    public void Add(string name, string defaultValue)
    {
        _values.TryAdd(name, defaultValue);
    }

    public void Add(string name, bool defaultValue)
    {
        _values.TryAdd(name, defaultValue);
    }

    public void Parse(string[] args)
    {
        for (int i = 0; i < args.Length; i++)
        {
            if (!_values.ContainsKey(args[i]))
            {
                continue;
            }

            if (_values[args[i]] is bool)
            {
                _values[args[i]] = true;
            }
            else if (i + 1 < args.Length)
            {
                _values[args[i]] = args[i + 1];
            }
        }
    }

    public T Get<T>(string name)
    {
        if (!_values.TryGetValue(name, out object? value))
        {
            throw new ArgumentException($"Parameter {name} was not registered.", nameof(name));
        }

        try
        {
            return (T)Convert.ChangeType(value, typeof(T));
        }
        catch (Exception exception)
        {
            throw new ArgumentException(
                $"Could not convert parameter {name} to {typeof(T).Name}.",
                nameof(name),
                exception
            );
        }
    }
}
