using System.Globalization;
using System.Linq;
using System.Text;
using Cobalt.Base.IO;

namespace Cobalt;

public class BytesDump
{
	private string _dump;

	private readonly Atom _atom;

	private readonly bool _readAll;

	private readonly int _maxDisplay;

	public BytesDump(Atom bytes, bool readAll, int maxDisplay = 20)
	{
		_atom = bytes;
		_readAll = readAll;
		_maxDisplay = maxDisplay;
	}

	public BytesDump(Bytes bytes, bool readAll, int maxDisplay = 20)
	{
		_maxDisplay = maxDisplay;
		_dump = Calc(bytes, readAll);
	}

	public BytesDump(byte[] bytes, bool readAll, int maxDisplay = 20)
	{
		_maxDisplay = maxDisplay;
		_dump = Calc(Atom.CreateFromArray(bytes), readAll);
	}

	public override string ToString()
	{
		if (_dump == null)
		{
			_dump = Calc(_atom, _readAll);
		}
		return _dump;
	}

	private string Calc(Bytes bytes, bool readAll)
	{
		if (_dump != null)
		{
			return _dump;
		}
		byte? b = null;
		byte[] data = null;
		if (readAll)
		{
			data = new CobaltBinaryReader(bytes).ReadBytes(checked((int)bytes.Length));
			if (data.Length > 0 && data.All((byte b2) => b2 == data[0]))
			{
				b = data[0];
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("Length: {0}", new ByteSize(bytes.Length));
		if (b.HasValue)
		{
			stringBuilder.AppendFormat(", Single character sequence of {0}", b.Value);
		}
		if (data != null)
		{
			if (data.Length > _maxDisplay)
			{
				stringBuilder.AppendFormat(", First {0} bytes: {1}", _maxDisplay, string.Join(" ", from b2 in data.Take(_maxDisplay)
					select b2.ToString("X2", CultureInfo.InvariantCulture)));
			}
			else
			{
				stringBuilder.AppendFormat(", bytes: {0}", string.Join(" ", from b2 in data.Take(_maxDisplay)
					select b2.ToString("X2", CultureInfo.InvariantCulture)));
			}
		}
		return stringBuilder.ToString();
	}
}
