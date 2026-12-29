using System;
using System.Collections.Generic;
using System.Text;

namespace ParcelLink.AdapterDemo
{
    public interface ICourierService
    {
        void BookShipment(string city, int weightKg);
    }
}
