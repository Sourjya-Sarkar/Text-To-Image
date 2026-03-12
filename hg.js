// function myFilter(a, callback){
//     let result=[];
//     for(let i=0;i<a.length;i++){
//     if(callback(a[i],i,a)){
//         result.push(a[i]);
//         }
//     }
//     return result;
// }

// const num=[1,2,3,4,5,6,];
// const filter=myFilter(num,function(num) {
//     return num%2==0;
// });
// console.log(filter);


function myMap(arr, callback) {
    let result=[];
   
    for(let i=0;i<arr.length;i++){
        
            result.push(callback(arr[i],i,arr));
        }
    
    return result;
   // your logic here

    }
const nums = [10, 20, 30];

const result = myMap(nums, (num, index) => num + index);

console.log(result); 
// Expected output: [10, 21, 32]
