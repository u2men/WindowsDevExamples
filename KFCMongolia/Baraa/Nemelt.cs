using System;
using System.Collections.Generic;
using System.Text;

namespace KFCMongolia.Baraa;

public class Nemelt : Product, ICoupon
{
    //The product Nemelt can use coupon code
    public void ApplyCoupon(string couponCode) => throw new NotImplementedException();
}
