using System;
using System.Collections.Generic;
using System.Text;

namespace KFCMongolia;

public interface ICoupon
{
    public void ApplyCoupon(string couponCode);
}
