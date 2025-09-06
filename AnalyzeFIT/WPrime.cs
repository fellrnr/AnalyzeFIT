using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalyzeFIT
{

    //http://markliversedge.blogspot.com/2014/07/wbal-its-implementation-and-optimisation.html
    //Differential is faster/easier, integral is slower, more accurate
    //Integral requires Tau computed from avg power below CP
    //http://markliversedge.blogspot.com/2014/10/wbal-optimisation-by-mathematician.html
    //Matches is used in AllPlot.cpp - I'm not sure we need to include this
    class WPrime
    {
        public static List<double?> WPrimeCurve(List<double?> powersec, double WPrime, double criticalPower)
        {
            double minY, maxY;
            //double TAU, PCP_, CP, WPRIME, EXP;
            double CP, WPRIME;

            List<double?> values = new List<double?>();      // W' time series in 1s intervals
            //List<double> xvalues = new List<double>();      // W' time series in 1s intervals


            ///////////////////////
            //conversion to use GC code as much as possible 'as is'
            WPRIME = WPrime;
            int last = powersec.Count - 1;
            CP = criticalPower;
            ///////////////////////
            minY = WPRIME;
            maxY = WPRIME;
            //values.resize(last + 1);
            //xvalues.resize(last + 1);
            //xdvalues.resize(last + 1);
            List<double?> output = new List<double?>();

            double W = WPRIME;
            //for (int t = 0; t <= last; t++)
            double power = 0;
            foreach (double? p in powersec)
            {

                if(p != null)
                    power = (double)p;
                //if (smoothed.value(t) < CP)
                if (power < CP)
                {
                    W = W + (CP - power) * (WPRIME - W) / WPRIME;
                }
                else
                {
                    W = W + (CP - power);
                }

                if (W > maxY) maxY = W;
                if (W < minY) minY = W;

                values.Add(W);
                //xvalues[t] = (double)t / 60.00f;
            }


            return values;
        }

    }
}
