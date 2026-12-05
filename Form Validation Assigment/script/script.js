let Name=false;
let pass=false;
let confpass=false;
let pho=false;


const Full_Name_Reg=/^[a-zA-Z]+( [a-zA-Z]+)*$/;
const Full_Name_input=document.getElementById("fullname");
Full_Name_input.addEventListener("keyup",function(e) {
    const Full_Name_Error=document.getElementById("Full_Name_Error");
    if(!Full_Name_Reg.test(e.target.value))
    {
        Full_Name_Error.innerText="Invalid Name";
        Name=false;
    }else
    {
        Full_Name_Error.innerText="";
        Name=true;
    }
})



const Lowercase_Reg = /[a-z]/;
const Uppercase_Reg = /[A-Z]/;
const Number_Reg = /[0-9]/;
const Length_Reg = /.{8,}/;
const password=document.getElementById("password");
password.addEventListener("keyup",function(e)
{
    let message = "";
    const Password_Error=document.getElementById("password_Error");
    const hasLower = Lowercase_Reg.test(e.target.value);
    const hasUpper = Uppercase_Reg.test(e.target.value);
    const hasNumber = Number_Reg.test(e.target.value);
    const hasLength = Length_Reg.test(e.target.value);
    if(!hasLower)
    {
        message+="Must Contain Lower_Case Letter<br>";
    }
    if(!hasUpper)
    {
        message+="Must Contain Upper_Case Letter<br>";
    }
    if(!hasNumber)
    {
        message+="Must Contain Numbers<br>";
    }
    if(!hasLength)
    {
        message+="Must be 8 characters or more <br>";
    }
    Password_Error.innerHTML=message;
    checkConfirmPassword();
    pass = hasLower && hasUpper && hasNumber && hasLength;
})



const Confirm_Password=document.getElementById("confirm_password");
Confirm_Password.addEventListener("keyup",checkConfirmPassword)

function checkConfirmPassword()
{
  const confirm_password_Error=document.getElementById("confirm_password_Error");
    if(Confirm_Password.value !== password.value)
    {
        confirm_password_Error.innerText="Passwords do not match!";
        confpass=false;
    }else
    {
        confirm_password_Error.innerText="";
        confpass=true;
    }
}
const phone_Reg=/^(010|011|012|015)[0-9]{8}$/
const phone=document.getElementById("Phone");
phone.addEventListener("keyup",function(e){
    const Phone_Error=document.getElementById("Phone_Error");
    if(!phone_Reg.test(e.target.value))
    {
        Phone_Error.innerText="invalid number"
        pho=false;
    }else
    {
        Phone_Error.innerText="";
        pho=true;
    }
})



const form=document.getElementById("form");
form.addEventListener("submit",function(e)
{
    if(!(Name &&pass &&confpass &&pho))
    {
        e.preventDefault();
    }
})