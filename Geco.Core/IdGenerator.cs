namespace Geco.Core;

public class IdGenerator
{
	private static readonly DateTime Epoch = new(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
	private const int SequenceBits = 22;
	private const ulong SequenceMask = (1UL << SequenceBits) - 1;

	private ulong _lastTimestamp;
	private ulong _sequence;
	private readonly Lock _lock = new();

	public ulong GenerateId()
	{
		lock (_lock)
		{
			var timestamp = (ulong)(DateTime.UtcNow - Epoch).TotalMilliseconds;

			if (timestamp == _lastTimestamp)
			{
				_sequence = (_sequence + 1) & SequenceMask;
				if (_sequence == 0)
				{
					while (timestamp == _lastTimestamp)
						timestamp = (ulong)(DateTime.UtcNow - Epoch).TotalMilliseconds;
				}
			}
			else
			{
				_sequence = 0;
			}

			_lastTimestamp = timestamp;
			return (timestamp << SequenceBits) | _sequence;
		}
	}
}
