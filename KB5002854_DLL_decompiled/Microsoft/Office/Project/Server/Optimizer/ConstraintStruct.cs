using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Optimizer;

public class ConstraintStruct
{
	public int number_of_variables;

	public List<double> constraints_values;

	public double min_limit;

	public double max_limit;

	public int points;
}
