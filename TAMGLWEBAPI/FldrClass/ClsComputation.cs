namespace TAMGLWebAPI.FldrClass
{
	public class ClsComputation
	{
		public double GetActDisct(double grossamt, double vardd1, double vardd2, double vardd3)
		{
			double privdd1 = grossamt * vardd1;
			double privdd2 = (grossamt - privdd1) * vardd2;
			double privdd3 = (grossamt - (privdd1 + privdd2)) * vardd3;
			double pldtotalactdisc = privdd1 + privdd2 + privdd3;
			return pldtotalactdisc;
		}
	}
}
