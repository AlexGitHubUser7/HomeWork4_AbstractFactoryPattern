using HomeWork4_AbstractFactoryPattern;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Client
{
    private Driver driver;
    private Movement movement;
    public Client(AbstractTaxiFactory factory)
    {
        driver = factory.CreateDriver();
        movement = factory.CreateMovement();
    }
    public void Drive()
    {
        driver.DriverLicense();
    }
    public void Move()
    {
        movement.Move();
    }
}
