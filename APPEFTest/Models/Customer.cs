using System.ComponentModel.DataAnnotations;

namespace APPEFTest.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }

        [Timestamp] //concurrency token
        public byte[] RowVersion { get; set; }
    }
}


/*
 customer Ram Rowversion - 1-Ram-AAAAAAAAB9I= - AAAAAAAAB9B=  --   AAAAAAAAB9G=

 A - 1-Ram-AAAAAAAAB9I= - rowversion match -    1-Shyam-AAAAAAAAB9B=  successfully updated the record
 
 B - 1-Ram-AAAAAAAAB9I= -  1-Rajesh- AAAAAAAAB9I=  --- concurrency exception

refresh the page

access again

B - 1-Ram-AAAAAAAAB9B=---  1-Rajesh- AAAAAAAAB9I= -- updated 

2 seat remaining 

A -  apply got the successfull

B - apply --its also got the successfull noification
 
 
 */




