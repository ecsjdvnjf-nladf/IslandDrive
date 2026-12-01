$.validator.addMethod("minimumage", function(value, element, param){
    if(!value) return true;

    var dateOfbirth = new Date(value);
    var tdy = new Date();
    var age = tdy.getFullYear() - dateOfbirth.getFullYear();
    var m = tdy.getMonth() - dateOfbirth.getMonth();

    if(m< 0 || (m === 0 && tdy.getDate() < dateOfBirth())) {
        age--;
    }
    return age >= parseInt(param);
});

$.validator.unobtrusive.adapters.addSingleVal("minimumage", age);