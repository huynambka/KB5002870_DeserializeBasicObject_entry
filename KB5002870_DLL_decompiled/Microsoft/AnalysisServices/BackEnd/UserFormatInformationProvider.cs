namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class UserFormatInformationProvider : IFormatInformationProvider
{
	private FormatInformation formatInformation;

	public FormatInformation FormatInformation
	{
		get
		{
			if (formatInformation == null)
			{
				return FormatInformation.DefaultFormating;
			}
			return formatInformation;
		}
		set
		{
			formatInformation = value;
		}
	}

	public FormatInformation GetFormatInformation()
	{
		return FormatInformation;
	}

	public UserFormatInformationProvider()
	{
	}

	public UserFormatInformationProvider(FormatInformation formatInformation)
	{
		FormatInformation = formatInformation;
	}
}
