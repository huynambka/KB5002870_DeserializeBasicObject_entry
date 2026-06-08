using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class FailureQualityAssurance
{
	private CyclicCounter m_counter;

	private int m_failures;

	private string m_message;

	private string m_name;

	internal FailureQualityAssurance(int failures, int occurrences, string message, string name)
	{
		m_counter = new CyclicCounter(occurrences);
		m_failures = failures;
		m_message = message;
		m_name = name;
	}

	internal void Success()
	{
		m_counter.Push(occurrence: false);
	}

	internal void Fail(Exception e)
	{
		ULS.SendTraceTag(78554u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "{0}: Failure Quality Assurance was notified of a failure. This is failure no. {1}. Error was: {2}", m_name, m_counter.TrueCount, e);
		m_counter.Push(occurrence: true);
		if (m_counter.TrueCount >= m_failures)
		{
			ULS.SendTraceTag(78555u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "{0}: Failure Quality Assurance encountered {1} errors. Will throw a CriticalException now. Error was: {2}", m_name, m_failures, e);
			throw new CriticalException(m_message, e);
		}
	}
}
