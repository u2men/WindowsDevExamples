using System;
using System.Collections.Generic;
using System.Text;
using KFCMongolia.Baraa;

namespace KFCMongolia;

public class Basket : Cart, ICoupon
{
    public void ApplyCoupon(string couponCode) {
        throw new NotImplementedException();
    }
}
