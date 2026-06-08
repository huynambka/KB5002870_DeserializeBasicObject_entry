using System;

namespace Cobalt;

public class StoreDoctorException : Exception
{
	public StoreDoctorException()
	{
	}

	public StoreDoctorException(string message)
		: base(message)
	{
	}
}
