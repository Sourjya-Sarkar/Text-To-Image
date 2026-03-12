import axios from 'axios';

// axios.get('https://dummyjson.com/users')
//  .then(response => {
//     console.log(response.data); 
//   })
//   .catch(error => {
//     console.error('Error fetching data:', error);
//   });

//   const promises=[axios.get("https://dummyjson.com/users/1"),
//     axios.get("https://dummyjson.com/users/2"),
//     axios.get("https://dummyjson.com/users/3"),
//     axios.get("https://dummyjson.com/users/4"),
//     axios.get("https://dummyjson.com/users/5")
//   ]

//           Promise.all(promises)
//           .then(results => {
//             console.log("Parallel Done", results);
//           })

//           .catch(error => {
//             console.error("One of the fetches failed:", error);
//           });

         
axios.get('https://dummyjson.com/users/1')
  .then(response => {
   console.log(response.data);
         axios.get('https://dummyjson.com/users/2').then(response => { 
    
console.log(response.data);
    axios.get('https://dummyjson.com/users/3')
  .then(response => { 
    console.log(response.data);
    
 axios.get('https://dummyjson.com/users/4')
  .then(response => {
    console.log(response.data);
     axios.get('https://dummyjson.com/users/5')
  .then(response => {
    
    console.log(response.data);
});
  });
});
         });
         
        });
        
         