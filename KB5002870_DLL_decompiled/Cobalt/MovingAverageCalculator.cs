using System.Linq;
using Cobalt.Base.Collections;

namespace Cobalt;

public class MovingAverageCalculator
{
	private readonly CircularList<double> _window;

	public double Average => _window.Average((double x) => x);

	public MovingAverageCalculator(int length)
	{
		_window = new CircularList<double>(length);
	}

	public void Add(double value)
	{
		_window.Add(value);
	}
}
